// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using DebuggingMadeJoyful.Aspire.Hosting.Dart.Protocol;
using Microsoft.Extensions.Logging;

namespace DebuggingMadeJoyful.Aspire.Hosting.Dart;

/// <summary>
/// Client for communicating with the Flutter daemon via JSON-RPC protocol.
/// </summary>
/// <remarks>
/// <para>
/// The Flutter daemon protocol uses JSON-RPC over stdin/stdout when Flutter is run with the
/// <c>--machine</c> flag. Messages are JSON arrays containing request, response, or event objects.
/// </para>
/// <para>
/// This client handles:
/// <list type="bullet">
/// <item>Sending commands (hot reload, hot restart, stop, etc.)</item>
/// <item>Tracking request IDs and correlating responses</item>
/// <item>Parsing events and forwarding logs</item>
/// </list>
/// </para>
/// </remarks>
public class FlutterDaemonClient : IAsyncDisposable
{
    private readonly Process _process;
    private readonly ILogger? _logger;
    private readonly ConcurrentDictionary<int, TaskCompletionSource<DaemonResponse>> _pendingRequests = new();
    private readonly StringBuilder _outputBuffer = new();
    private int _nextRequestId;
    private bool _disposed;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        PropertyNameCaseInsensitive = true
    };

    /// <summary>
    /// Gets the app ID assigned by Flutter after the app starts.
    /// </summary>
    public string? AppId { get; private set; }

    /// <summary>
    /// Gets the WebSocket URI for the VM service (for debugging).
    /// </summary>
    public string? VmServiceUri { get; private set; }

    /// <summary>
    /// Gets whether the app is ready to receive commands.
    /// </summary>
    public bool IsReady { get; private set; }

    /// <summary>
    /// Gets whether the app supports hot restart.
    /// </summary>
    public bool SupportsRestart { get; private set; }

    /// <summary>
    /// Event raised when a log message is received from the daemon.
    /// </summary>
    public event Action<string, bool>? LogReceived;

    /// <summary>
    /// Event raised when the app is ready to receive commands.
    /// </summary>
    public event Action<string>? AppReady;

    /// <summary>
    /// Event raised when the app stops.
    /// </summary>
    public event Action<string?>? AppStopped;

    /// <summary>
    /// Event raised when a progress update is received.
    /// </summary>
    public event Action<string, bool>? ProgressUpdated;

    /// <summary>
    /// Event raised when the web launch URL is available.
    /// </summary>
    public event Action<string>? WebLaunchUrlReceived;

    /// <summary>
    /// Creates a new Flutter daemon client attached to the given process.
    /// </summary>
    /// <param name="process">The Flutter process started with --machine flag.</param>
    /// <param name="logger">Optional logger for diagnostics.</param>
    public FlutterDaemonClient(Process process, ILogger? logger = null)
    {
        _process = process ?? throw new ArgumentNullException(nameof(process));
        _logger = logger;

        _process.OutputDataReceived += OnOutputDataReceived;
        _process.ErrorDataReceived += OnErrorDataReceived;
        _process.BeginOutputReadLine();
        _process.BeginErrorReadLine();
    }

    private void OnOutputDataReceived(object sender, DataReceivedEventArgs e)
    {
        if (string.IsNullOrEmpty(e.Data))
        {
            return;
        }

        ProcessDaemonOutput(e.Data);
    }

    private void OnErrorDataReceived(object sender, DataReceivedEventArgs e)
    {
        if (!string.IsNullOrEmpty(e.Data))
        {
            // Forward stderr as error logs
            LogReceived?.Invoke(e.Data, true);
        }
    }

    private void ProcessDaemonOutput(string line)
    {
        // Flutter daemon messages are JSON arrays on single lines
        // Each line is a complete message: [{"event":"app.log",...}]
        var trimmed = line.Trim();
        if (!trimmed.StartsWith('['))
        {
            // Not a daemon message - might be raw output before daemon mode starts
            LogReceived?.Invoke(line, false);
            return;
        }

        try
        {
            using var doc = JsonDocument.Parse(trimmed);
            if (doc.RootElement.ValueKind != JsonValueKind.Array)
            {
                return;
            }

            foreach (var element in doc.RootElement.EnumerateArray())
            {
                ProcessMessage(element);
            }
        }
        catch (JsonException ex)
        {
            _logger?.LogWarning(ex, "Failed to parse daemon message: {Message}", trimmed);
            // Forward unparseable output as log
            LogReceived?.Invoke(line, false);
        }
    }

    private void ProcessMessage(JsonElement element)
    {
        // Check if it's an event (has "event" property)
        if (element.TryGetProperty("event", out var eventProp))
        {
            var eventName = eventProp.GetString();
            var eventParams = element.TryGetProperty("params", out var paramsElement)
                ? paramsElement
                : default;

            ProcessEvent(eventName, eventParams);
            return;
        }

        // Check if it's a response (has "id" property)
        if (element.TryGetProperty("id", out var idProp))
        {
            var id = idProp.GetInt32();
            var response = JsonSerializer.Deserialize<DaemonResponse>(element.GetRawText(), JsonOptions);

            if (response != null && _pendingRequests.TryRemove(id, out var tcs))
            {
                tcs.TrySetResult(response);
            }
        }
    }

    private void ProcessEvent(string? eventName, JsonElement paramsElement)
    {
        if (string.IsNullOrEmpty(eventName))
        {
            return;
        }

        _logger?.LogDebug("Received daemon event: {Event}", eventName);

        switch (eventName)
        {
            case "app.start":
                var startEvent = DeserializeParams<AppStartEvent>(paramsElement);
                if (startEvent != null)
                {
                    AppId = startEvent.AppId;
                    SupportsRestart = startEvent.SupportsRestart;
                    LogReceived?.Invoke($"Flutter app starting (mode: {startEvent.Mode})", false);
                }
                break;

            case "app.debugPort":
                var debugPortEvent = DeserializeParams<AppDebugPortEvent>(paramsElement);
                if (debugPortEvent != null)
                {
                    VmServiceUri = debugPortEvent.WsUri;
                    LogReceived?.Invoke($"VM Service available at: {debugPortEvent.WsUri}", false);
                }
                break;

            case "app.started":
                IsReady = true;
                AppReady?.Invoke(AppId ?? "unknown");
                LogReceived?.Invoke("Flutter app ready - hot reload enabled", false);
                break;

            case "app.log":
            case "daemon.log":
                var logEvent = DeserializeParams<AppLogEvent>(paramsElement);
                if (logEvent?.Log != null)
                {
                    LogReceived?.Invoke(logEvent.Log, logEvent.Error);
                }
                break;

            case "app.progress":
                var progressEvent = DeserializeParams<AppProgressEvent>(paramsElement);
                if (progressEvent != null)
                {
                    var message = progressEvent.Message ?? progressEvent.ProgressId ?? "Working...";
                    ProgressUpdated?.Invoke(message, progressEvent.Finished);
                    if (!string.IsNullOrEmpty(progressEvent.Message))
                    {
                        LogReceived?.Invoke(progressEvent.Message, false);
                    }
                }
                break;

            case "app.stop":
                var stopEvent = DeserializeParams<AppStopEvent>(paramsElement);
                IsReady = false;
                AppStopped?.Invoke(stopEvent?.Error);
                if (!string.IsNullOrEmpty(stopEvent?.Error))
                {
                    LogReceived?.Invoke($"App stopped with error: {stopEvent.Error}", true);
                }
                else
                {
                    LogReceived?.Invoke("Flutter app stopped", false);
                }
                break;

            case "app.webLaunchUrl":
                var webEvent = DeserializeParams<AppWebLaunchUrlEvent>(paramsElement);
                if (webEvent?.Url != null)
                {
                    WebLaunchUrlReceived?.Invoke(webEvent.Url);
                    LogReceived?.Invoke($"Web app available at: {webEvent.Url}", false);
                }
                break;

            case "daemon.showMessage":
                var showMessage = DeserializeParams<DaemonShowMessageEvent>(paramsElement);
                if (showMessage != null)
                {
                    var isError = showMessage.Level == "error";
                    var msg = string.IsNullOrEmpty(showMessage.Title)
                        ? showMessage.Message
                        : $"{showMessage.Title}: {showMessage.Message}";
                    if (!string.IsNullOrEmpty(msg))
                    {
                        LogReceived?.Invoke(msg, isError);
                    }
                }
                break;

            default:
                _logger?.LogDebug("Unhandled daemon event: {Event}", eventName);
                break;
        }
    }

    private T? DeserializeParams<T>(JsonElement paramsElement) where T : class
    {
        if (paramsElement.ValueKind == JsonValueKind.Undefined)
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<T>(paramsElement.GetRawText(), JsonOptions);
        }
        catch (JsonException ex)
        {
            _logger?.LogWarning(ex, "Failed to deserialize params as {Type}", typeof(T).Name);
            return null;
        }
    }

    /// <summary>
    /// Sends a command to the Flutter daemon and waits for the response.
    /// </summary>
    /// <param name="method">The method name (e.g., "app.restart").</param>
    /// <param name="parameters">The method parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The daemon response.</returns>
    public async Task<DaemonResponse> SendCommandAsync(string method, object? parameters = null, CancellationToken cancellationToken = default)
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(FlutterDaemonClient));
        }

        var requestId = Interlocked.Increment(ref _nextRequestId);
        var request = new DaemonRequest
        {
            Method = method,
            Params = parameters,
            Id = requestId
        };

        var tcs = new TaskCompletionSource<DaemonResponse>(TaskCreationOptions.RunContinuationsAsynchronously);
        _pendingRequests[requestId] = tcs;

        try
        {
            // Send as JSON array
            var json = JsonSerializer.Serialize(new[] { request }, JsonOptions);
            _logger?.LogDebug("Sending daemon command: {Command}", json);

            await _process.StandardInput.WriteLineAsync(json);
            await _process.StandardInput.FlushAsync();

            // Wait for response with timeout
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(TimeSpan.FromSeconds(30));

            var completedTask = await Task.WhenAny(tcs.Task, Task.Delay(-1, cts.Token));

            if (completedTask != tcs.Task)
            {
                throw new TimeoutException($"Timeout waiting for response to {method}");
            }

            return await tcs.Task;
        }
        catch (OperationCanceledException)
        {
            _pendingRequests.TryRemove(requestId, out _);
            throw;
        }
    }

    /// <summary>
    /// Performs a hot reload on the Flutter app.
    /// </summary>
    /// <returns>The result message from the daemon.</returns>
    public async Task<string> HotReloadAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(AppId))
        {
            return "App not ready - no app ID available";
        }

        if (!IsReady)
        {
            return "App not ready for hot reload";
        }

        var response = await SendCommandAsync("app.restart", new AppRestartParams
        {
            AppId = AppId,
            FullRestart = false,
            Reason = "manual"
        }, cancellationToken);

        if (response.IsError)
        {
            return $"Hot reload failed: {response.Error?.Message}";
        }

        var result = DeserializeResult<AppRestartResult>(response.Result);
        return result?.Message ?? "Hot reload completed";
    }

    /// <summary>
    /// Performs a hot restart on the Flutter app.
    /// </summary>
    /// <returns>The result message from the daemon.</returns>
    public async Task<string> HotRestartAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(AppId))
        {
            return "App not ready - no app ID available";
        }

        if (!IsReady)
        {
            return "App not ready for hot restart";
        }

        var response = await SendCommandAsync("app.restart", new AppRestartParams
        {
            AppId = AppId,
            FullRestart = true,
            Reason = "manual"
        }, cancellationToken);

        if (response.IsError)
        {
            return $"Hot restart failed: {response.Error?.Message}";
        }

        var result = DeserializeResult<AppRestartResult>(response.Result);
        return result?.Message ?? "Hot restart completed";
    }

    /// <summary>
    /// Detaches from the Flutter app without stopping it.
    /// </summary>
    public async Task<string> DetachAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(AppId))
        {
            return "App not ready - no app ID available";
        }

        var response = await SendCommandAsync("app.detach", new AppStopParams
        {
            AppId = AppId
        }, cancellationToken);

        if (response.IsError)
        {
            return $"Detach failed: {response.Error?.Message}";
        }

        return "Detached from Flutter app";
    }

    /// <summary>
    /// Stops the Flutter app.
    /// </summary>
    public async Task<string> StopAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(AppId))
        {
            return "App not ready - no app ID available";
        }

        var response = await SendCommandAsync("app.stop", new AppStopParams
        {
            AppId = AppId
        }, cancellationToken);

        if (response.IsError)
        {
            return $"Stop failed: {response.Error?.Message}";
        }

        return "Flutter app stopped";
    }

    /// <summary>
    /// Calls a VM service extension.
    /// </summary>
    /// <param name="methodName">The service extension method name.</param>
    /// <param name="parameters">Optional parameters for the extension.</param>
    public async Task<DaemonResponse> CallServiceExtensionAsync(string methodName, Dictionary<string, object?>? parameters = null, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(AppId))
        {
            throw new InvalidOperationException("App not ready - no app ID available");
        }

        return await SendCommandAsync("app.callServiceExtension", new AppCallServiceExtensionParams
        {
            AppId = AppId,
            MethodName = methodName,
            Params = parameters
        }, cancellationToken);
    }

    private T? DeserializeResult<T>(object? result) where T : class
    {
        if (result == null)
        {
            return null;
        }

        try
        {
            if (result is JsonElement element)
            {
                return JsonSerializer.Deserialize<T>(element.GetRawText(), JsonOptions);
            }

            var json = JsonSerializer.Serialize(result, JsonOptions);
            return JsonSerializer.Deserialize<T>(json, JsonOptions);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        _process.OutputDataReceived -= OnOutputDataReceived;
        _process.ErrorDataReceived -= OnErrorDataReceived;

        // Cancel any pending requests
        foreach (var pending in _pendingRequests.Values)
        {
            pending.TrySetCanceled();
        }

        _pendingRequests.Clear();

        // Try to gracefully stop the app
        if (!_process.HasExited && !string.IsNullOrEmpty(AppId))
        {
            try
            {
                await StopAsync(new CancellationTokenSource(TimeSpan.FromSeconds(5)).Token);
            }
            catch
            {
                // Ignore errors during disposal
            }
        }

        GC.SuppressFinalize(this);
    }
}
