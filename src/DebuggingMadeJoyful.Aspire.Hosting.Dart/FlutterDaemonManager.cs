// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Collections.Immutable;
using System.Diagnostics;
using Aspire.Hosting.ApplicationModel;
using Microsoft.Extensions.Logging;

namespace DebuggingMadeJoyful.Aspire.Hosting.Dart;

/// <summary>
/// Manages the Flutter daemon process lifecycle for a Flutter resource.
/// </summary>
internal static class FlutterDaemonManager
{
    /// <summary>
    /// Starts the Flutter daemon process and sets up the daemon client for communication.
    /// </summary>
    public static async Task StartDaemonAsync(
        FlutterAppResource resource,
        InitializeResourceEvent initEvent,
        CancellationToken cancellationToken)
    {
        var logger = initEvent.Logger;
        var notifications = initEvent.Notifications;

        logger.LogInformation("FlutterDaemonManager.StartDaemonAsync invoked for resource: {ResourceName}", resource.Name);

        try
        {
            // Build command arguments (including resolving deferred dart-defines)
            var args = await BuildFlutterArgsAsync(resource, cancellationToken);
            var argsString = string.Join(" ", args);
            
            logger.LogInformation("Starting Flutter with args: flutter {Args}", argsString);

            // Publish starting state
            await notifications.PublishUpdateAsync(resource, state => state with
            {
                State = new ResourceStateSnapshot(KnownResourceStates.Starting, KnownResourceStateStyles.Info)
            });

            // Find flutter executable - on Windows it's a batch file that needs shell resolution
            var flutterPath = FindFlutterExecutable();
            
            // Create process with stdin/stdout redirection for daemon communication
            var startInfo = new ProcessStartInfo
            {
                FileName = flutterPath,
                Arguments = argsString,
                WorkingDirectory = resource.WorkingDirectory,
                UseShellExecute = false,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            var process = new Process { StartInfo = startInfo };

            if (!process.Start())
            {
                logger.LogError("Failed to start Flutter process");
                await notifications.PublishUpdateAsync(resource, state => state with
                {
                    State = new ResourceStateSnapshot(KnownResourceStates.FailedToStart, KnownResourceStateStyles.Error)
                });
                return;
            }

            resource.Process = process;

            // Publish process info
            await notifications.PublishUpdateAsync(resource, state => state with
            {
                Properties = state.Properties.Add(new ResourcePropertySnapshot("ProcessId", process.Id))
            });

            // Create daemon client for JSON-RPC communication
            // The client constructor starts reading stdout/stderr automatically
            var client = new FlutterDaemonClient(process, logger);
            resource.DaemonClient = client;

            // Forward log events to Aspire logs
            client.LogReceived += (message, isError) =>
            {
                if (isError)
                {
                    logger.LogWarning("{Message}", message);
                }
                else
                {
                    logger.LogInformation("{Message}", message);
                }
            };

            // Wait for app to be ready (with timeout)
            var readyTask = WaitForAppReadyAsync(client, cancellationToken);
            var timeoutTask = Task.Delay(TimeSpan.FromMinutes(5), cancellationToken);
            
            var completedTask = await Task.WhenAny(readyTask, timeoutTask);

            if (completedTask == readyTask && await readyTask)
            {
                logger.LogInformation("Flutter app is ready");
                await notifications.PublishUpdateAsync(resource, state => state with
                {
                    State = new ResourceStateSnapshot(KnownResourceStates.Running, KnownResourceStateStyles.Success)
                });
            }
            else
            {
                logger.LogWarning("Flutter app did not become ready within timeout");
                await notifications.PublishUpdateAsync(resource, state => state with
                {
                    State = new ResourceStateSnapshot("Starting (Timeout)", KnownResourceStateStyles.Warn)
                });
            }

            // Monitor for process exit
            _ = MonitorProcessExitAsync(process, resource, notifications, logger, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error starting Flutter daemon");
            await notifications.PublishUpdateAsync(resource, state => state with
            {
                State = new ResourceStateSnapshot(KnownResourceStates.FailedToStart, KnownResourceStateStyles.Error)
            });
        }
    }

    private static async Task<List<string>> BuildFlutterArgsAsync(FlutterAppResource resource, CancellationToken cancellationToken)
    {
        var args = new List<string> { "run", "--machine" };

        // Determine device/target
        if (resource.TargetPlatform != null)
        {
            // Desktop app
            args.Add("-d");
            args.Add(resource.TargetPlatform);
        }
        else if (resource.Browser.HasValue)
        {
            // Web app with specific browser
            args.Add("-d");
            args.Add(resource.Browser.Value switch
            {
                FlutterBrowser.Chrome => "chrome",
                FlutterBrowser.Edge => "edge",
                FlutterBrowser.Firefox => "firefox",
                _ => "web-server"
            });
        }
        else
        {
            // Default to web-server (headless)
            args.Add("-d");
            args.Add("web-server");
        }

        // Add port for web targets
        if (resource.TargetPlatform == null)
        {
            // Get allocated port from endpoint
            if (resource.TryGetEndpoints(out var endpoints))
            {
                var httpEndpoint = endpoints.FirstOrDefault(e => e.Name == "http");
                if (httpEndpoint != null)
                {
                    args.Add("--web-port");
                    args.Add(httpEndpoint.AllocatedEndpoint?.Port.ToString() ?? "8080");
                }
            }
        }

        // Resolve deferred dart-defines (ReferenceExpression, EndpointReference)
        foreach (var (name, value) in resource.DeferredDartDefines)
        {
            string? resolvedValue = null;

            if (value is ReferenceExpression refExpr)
            {
                resolvedValue = await refExpr.GetValueAsync(cancellationToken);
            }
            else if (value is EndpointReference endpoint)
            {
                resolvedValue = await endpoint.Property(EndpointProperty.Url).GetValueAsync(cancellationToken);
            }

            if (!string.IsNullOrEmpty(resolvedValue))
            {
                args.Add("--dart-define");
                args.Add($"{name}={resolvedValue}");
            }
        }

        // Add any additional args (static args added via WithDartDefine, WithOtlpExporter, etc.)
        args.AddRange(resource.AdditionalArgs);

        return args;
    }

    private static async Task<bool> WaitForAppReadyAsync(FlutterDaemonClient client, CancellationToken cancellationToken)
    {
        var tcs = new TaskCompletionSource<bool>();

        void OnReady(string appId)
        {
            tcs.TrySetResult(true);
        }

        client.AppReady += OnReady;

        try
        {
            using var registration = cancellationToken.Register(() => tcs.TrySetResult(false));
            return await tcs.Task;
        }
        finally
        {
            client.AppReady -= OnReady;
        }
    }

    private static async Task MonitorProcessExitAsync(
        Process process,
        FlutterAppResource resource,
        ResourceNotificationService notifications,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        try
        {
            await process.WaitForExitAsync(cancellationToken);

            var exitCode = process.ExitCode;
            logger.LogInformation("Flutter process exited with code {ExitCode}", exitCode);

            var state = exitCode == 0
                ? new ResourceStateSnapshot(KnownResourceStates.Finished, KnownResourceStateStyles.Success)
                : new ResourceStateSnapshot(KnownResourceStates.FailedToStart, KnownResourceStateStyles.Error);

            await notifications.PublishUpdateAsync(resource, s => s with { State = state });
        }
        catch (OperationCanceledException)
        {
            // Expected during shutdown - try to gracefully stop
            try
            {
                if (resource.DaemonClient != null)
                {
                    await resource.DaemonClient.StopAsync();
                }
            }
            catch
            {
                // Ignore errors during shutdown
            }

            try
            {
                if (!process.HasExited)
                {
                    process.Kill(entireProcessTree: true);
                }
            }
            catch
            {
                // Ignore errors during shutdown
            }
        }
    }

    private static string FindFlutterExecutable()
    {
        // On Windows, flutter is a batch file (flutter.bat)
        // On Unix, it's a shell script or binary
        var isWindows = OperatingSystem.IsWindows();
        var flutterName = isWindows ? "flutter.bat" : "flutter";

        // Check if flutter is in PATH
        var pathEnv = Environment.GetEnvironmentVariable("PATH") ?? "";
        var pathSeparator = isWindows ? ';' : ':';

        foreach (var dir in pathEnv.Split(pathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            var candidate = Path.Combine(dir, flutterName);
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        // Fallback: check common Flutter installation locations
        if (isWindows)
        {
            var commonPaths = new[]
            {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "flutter", "bin", "flutter.bat"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "flutter", "bin", "flutter.bat"),
                @"C:\flutter\bin\flutter.bat",
                @"C:\src\flutter\bin\flutter.bat"
            };

            foreach (var path in commonPaths)
            {
                if (File.Exists(path))
                {
                    return path;
                }
            }
        }

        // Last resort - just return "flutter" and let the OS try to find it
        // This will fail with a clear error if flutter isn't installed
        return flutterName;
    }
}
