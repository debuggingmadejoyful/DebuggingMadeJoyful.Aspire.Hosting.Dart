// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Net;
using System.Net.Sockets;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Eventing;
using DebuggingMadeJoyful.Aspire.Hosting.Dart;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Aspire.Hosting;

/// <summary>
/// Provides extension methods for adding Dart and Flutter applications to an <see cref="IDistributedApplicationBuilder"/>.
/// </summary>
public static class DartHostingExtensions
{
    /// <summary>
    /// Adds a Dart application to the application model.
    /// </summary>
    /// <param name="builder">The <see cref="IDistributedApplicationBuilder"/> to add the resource to.</param>
    /// <param name="name">The name of the resource.</param>
    /// <param name="projectDirectory">The path to the directory containing the Dart project (with pubspec.yaml).</param>
    /// <param name="entrypoint">The path to the Dart entrypoint file relative to the project directory. Defaults to "bin/main.dart".</param>
    /// <param name="args">Optional arguments to pass to the Dart application.</param>
    /// <returns>A reference to the <see cref="IResourceBuilder{T}"/>.</returns>
    /// <remarks>
    /// <para>
    /// This method runs a Dart application using <c>dart run &lt;entrypoint&gt;</c>. The Dart SDK must be
    /// available on the PATH.
    /// </para>
    /// <para>
    /// If the project directory contains a <c>pubspec.yaml</c> file, <c>dart pub get</c> will be
    /// run automatically before starting the application to ensure dependencies are available.
    /// </para>
    /// </remarks>
    /// <example>
    /// Add a Dart server application:
    /// <code lang="csharp">
    /// var builder = DistributedApplication.CreateBuilder(args);
    ///
    /// builder.AddDartApp("api", "../dart-api", "bin/server.dart")
    ///        .WithHttpEndpoint(port: 8080);
    ///
    /// builder.Build().Run();
    /// </code>
    /// </example>
    public static IResourceBuilder<DartAppResource> AddDartApp(
        this IDistributedApplicationBuilder builder,
        [ResourceName] string name,
        string projectDirectory,
        string entrypoint = "bin/main.dart",
        string[]? args = null)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentException.ThrowIfNullOrEmpty(name);
        ArgumentException.ThrowIfNullOrEmpty(projectDirectory);
        ArgumentException.ThrowIfNullOrEmpty(entrypoint);

        var projectPath = Path.GetFullPath(projectDirectory, builder.AppHostDirectory);
        var resource = new DartAppResource(name, "dart", projectPath);

        var resourceBuilder = builder.AddResource(resource)
            .WithArgs(context =>
            {
                context.Args.Add("run");
                context.Args.Add(entrypoint);

                if (args != null)
                {
                    foreach (var arg in args)
                    {
                        context.Args.Add(arg);
                    }
                }
            })
            .WithIconName("CodeDart")
            .WithOtlpExporter();

        // Auto-run pub get if pubspec.yaml exists
        if (builder.ExecutionContext.IsRunMode && File.Exists(Path.Combine(projectPath, "pubspec.yaml")))
        {
            AddDartPubGetInstaller(resourceBuilder);
        }

        return resourceBuilder;
    }

    /// <summary>
    /// Adds a Flutter web application to the application model.
    /// </summary>
    /// <param name="builder">The <see cref="IDistributedApplicationBuilder"/> to add the resource to.</param>
    /// <param name="name">The name of the resource.</param>
    /// <param name="projectDirectory">The path to the directory containing the Flutter project (with pubspec.yaml).</param>
    /// <param name="args">Optional arguments to pass to the Flutter application.</param>
    /// <returns>A reference to the <see cref="IResourceBuilder{T}"/>.</returns>
    /// <remarks>
    /// <para>
    /// This method runs a Flutter web application using <c>flutter run -d web-server</c>. The Flutter SDK
    /// must be available on the PATH.
    /// </para>
    /// <para>
    /// If the project directory contains a <c>pubspec.yaml</c> file, <c>flutter pub get</c> will be
    /// run automatically before starting the application to ensure dependencies are available.
    /// </para>
    /// <para>
    /// The Flutter web server will automatically bind to the configured HTTP endpoint port.
    /// </para>
    /// </remarks>
    /// <example>
    /// Add a Flutter web application:
    /// <code lang="csharp">
    /// var builder = DistributedApplication.CreateBuilder(args);
    ///
    /// builder.AddFlutterApp("frontend", "../flutter-web")
    ///        .WithHttpEndpoint(port: 8080)
    ///        .WithExternalHttpEndpoints();
    ///
    /// builder.Build().Run();
    /// </code>
    /// </example>
    public static IResourceBuilder<FlutterAppResource> AddFlutterApp(
        this IDistributedApplicationBuilder builder,
        [ResourceName] string name,
        string projectDirectory,
        string[]? args = null)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentException.ThrowIfNullOrEmpty(name);
        ArgumentException.ThrowIfNullOrEmpty(projectDirectory);

        var projectPath = Path.GetFullPath(projectDirectory, builder.AppHostDirectory);
        var resource = new FlutterAppResource(name, projectPath);

        // Store additional args
        if (args != null)
        {
            resource.AdditionalArgs.AddRange(args);
        }

        var resourceBuilder = builder.AddResource(resource)
            .WithHttpEndpoint(env: "PORT")
            .WithInitialState(new CustomResourceSnapshot
            {
                ResourceType = "Flutter Web App",
                State = new ResourceStateSnapshot(KnownResourceStates.NotStarted, KnownResourceStateStyles.Info),
                Properties = []
            })
            .WithIconName("CodeFlutter")
            .WithOtlpExporter();

        // Set up daemon process management using eventing
        if (builder.ExecutionContext.IsRunMode)
        {
            resourceBuilder.OnInitializeResource(async (resource, evt, ct) =>
            {
                // Manually allocate endpoint for web apps since DCP doesn't do it for custom resources
                if (resource.TryGetEndpoints(out var endpoints))
                {
                    var httpEndpoint = endpoints.OfType<EndpointAnnotation>().FirstOrDefault(e => e.Name == "http");
                    if (httpEndpoint != null && httpEndpoint.AllocatedEndpoint == null)
                    {
                        // Use specified port or find an available one
                        var port = httpEndpoint.Port ?? GetAvailablePort();
                        httpEndpoint.AllocatedEndpoint = new AllocatedEndpoint(httpEndpoint, "localhost", port);
                    }
                }

                // Start the Flutter daemon
                await FlutterDaemonManager.StartDaemonAsync(resource, evt, ct);
            });

            // Handle shutdown - clean up daemon when Aspire host stops
            RegisterDaemonShutdown(builder, resource);

            // Auto-run flutter pub get if pubspec.yaml exists
            if (File.Exists(Path.Combine(projectPath, "pubspec.yaml")))
            {
                AddFlutterPubGetInstaller(resourceBuilder);
            }
        }

        // Add interactive commands (hot reload, etc.)
        AddFlutterInteractiveCommands(resourceBuilder);

        return resourceBuilder;
    }

    /// <summary>
    /// Adds a Flutter desktop application to the application model.
    /// </summary>
    /// <param name="builder">The <see cref="IDistributedApplicationBuilder"/> to add the resource to.</param>
    /// <param name="name">The name of the resource.</param>
    /// <param name="projectDirectory">The path to the directory containing the Flutter project (with pubspec.yaml).</param>
    /// <param name="platform">The target platform: "windows", "macos", or "linux". Defaults to the current platform.</param>
    /// <param name="args">Optional arguments to pass to the Flutter application.</param>
    /// <returns>A reference to the <see cref="IResourceBuilder{T}"/>.</returns>
    /// <remarks>
    /// <para>
    /// This method runs a Flutter desktop application using <c>flutter run -d &lt;platform&gt;</c>. The Flutter SDK
    /// must be available on the PATH with desktop support enabled for the target platform.
    /// </para>
    /// </remarks>
    /// <example>
    /// Add a Flutter desktop application:
    /// <code lang="csharp">
    /// var builder = DistributedApplication.CreateBuilder(args);
    ///
    /// builder.AddFlutterDesktopApp("desktop-app", "../flutter-desktop", "windows");
    ///
    /// builder.Build().Run();
    /// </code>
    /// </example>
    public static IResourceBuilder<FlutterAppResource> AddFlutterDesktopApp(
        this IDistributedApplicationBuilder builder,
        [ResourceName] string name,
        string projectDirectory,
        string? platform = null,
        string[]? args = null)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentException.ThrowIfNullOrEmpty(name);
        ArgumentException.ThrowIfNullOrEmpty(projectDirectory);

        platform ??= GetCurrentPlatform();
        var projectPath = Path.GetFullPath(projectDirectory, builder.AppHostDirectory);
        var resource = new FlutterAppResource(name, projectPath)
        {
            TargetPlatform = platform
        };

        // Store additional args
        if (args != null)
        {
            resource.AdditionalArgs.AddRange(args);
        }

        var resourceBuilder = builder.AddResource(resource)
            .WithInitialState(new CustomResourceSnapshot
            {
                ResourceType = "Flutter Desktop App",
                State = new ResourceStateSnapshot(KnownResourceStates.NotStarted, KnownResourceStateStyles.Info),
                Properties = [new ResourcePropertySnapshot("Platform", platform)]
            })
            .WithIconName("CodeFlutter")
            .WithOtlpExporter();

        // Set up daemon process management using eventing
        if (builder.ExecutionContext.IsRunMode)
        {
            resourceBuilder.OnInitializeResource(async (resource, evt, ct) =>
            {
                await FlutterDaemonManager.StartDaemonAsync(resource, evt, ct);
            });

            // Handle shutdown - clean up daemon when Aspire host stops
            RegisterDaemonShutdown(builder, resource);

            // Auto-run flutter pub get if pubspec.yaml exists
            if (File.Exists(Path.Combine(projectPath, "pubspec.yaml")))
            {
                AddFlutterPubGetInstaller(resourceBuilder);
            }
        }

        // Add interactive commands (hot reload, etc.)
        AddFlutterInteractiveCommands(resourceBuilder);

        return resourceBuilder;
    }

    /// <summary>
    /// Adds a compile-time environment variable to the Flutter application using <c>--dart-define</c>.
    /// </summary>
    /// <param name="builder">The resource builder.</param>
    /// <param name="name">The name of the environment variable.</param>
    /// <param name="value">The value of the environment variable.</param>
    /// <returns>A reference to the <see cref="IResourceBuilder{T}"/>.</returns>
    /// <remarks>
    /// <para>
    /// This method passes environment variables to the Flutter application at compile time using
    /// the <c>--dart-define</c> flag. These values can be accessed in Dart code using
    /// <c>String.fromEnvironment('NAME')</c>, <c>bool.fromEnvironment('NAME')</c>, or
    /// <c>int.fromEnvironment('NAME')</c>.
    /// </para>
    /// <para>
    /// This is the recommended way to inject configuration into Flutter web applications, as
    /// traditional environment variables set via <see cref="ResourceBuilderExtensions.WithEnvironment{T}(IResourceBuilder{T}, string, string)"/>
    /// are not accessible to Dart code running in the browser.
    /// </para>
    /// </remarks>
    /// <example>
    /// Inject API configuration into a Flutter app:
    /// <code lang="csharp">
    /// var api = builder.AddProject&lt;Projects.ApiService&gt;("api");
    ///
    /// builder.AddFlutterApp("frontend", "../flutter-web")
    ///        .WithDartDefine("API_URL", api.GetEndpoint("http"));
    /// </code>
    /// In Dart code:
    /// <code lang="dart">
    /// const apiUrl = String.fromEnvironment('API_URL');
    /// </code>
    /// </example>
    public static IResourceBuilder<FlutterAppResource> WithDartDefine(
        this IResourceBuilder<FlutterAppResource> builder,
        string name,
        string value)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentException.ThrowIfNullOrEmpty(name);
        ArgumentNullException.ThrowIfNull(value);

        builder.Resource.AdditionalArgs.Add("--dart-define");
        builder.Resource.AdditionalArgs.Add($"{name}={value}");

        return builder;
    }

    /// <summary>
    /// Adds a compile-time environment variable to the Flutter application using <c>--dart-define</c>.
    /// </summary>
    /// <param name="builder">The resource builder.</param>
    /// <param name="name">The name of the environment variable.</param>
    /// <param name="value">The value of the environment variable as a resource builder expression.</param>
    /// <returns>A reference to the <see cref="IResourceBuilder{T}"/>.</returns>
    /// <remarks>
    /// <para>
    /// This overload allows you to pass dynamic values from other resources (such as endpoints or
    /// connection strings) to the Flutter application at compile time.
    /// </para>
    /// </remarks>
    /// <example>
    /// Inject an API endpoint into a Flutter app:
    /// <code lang="csharp">
    /// var api = builder.AddProject&lt;Projects.ApiService&gt;("api");
    ///
    /// builder.AddFlutterApp("frontend", "../flutter-web")
    ///        .WithDartDefine("API_URL", api.GetEndpoint("http"));
    /// </code>
    /// </example>
    public static IResourceBuilder<FlutterAppResource> WithDartDefine(
        this IResourceBuilder<FlutterAppResource> builder,
        string name,
        ReferenceExpression value)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentException.ThrowIfNullOrEmpty(name);
        ArgumentNullException.ThrowIfNull(value);

        // Store for resolution at runtime
        builder.Resource.DeferredDartDefines.Add((name, value));

        return builder;
    }

    /// <summary>
    /// Adds a compile-time environment variable to the Flutter application using <c>--dart-define</c>.
    /// </summary>
    /// <param name="builder">The resource builder.</param>
    /// <param name="name">The name of the environment variable.</param>
    /// <param name="value">The value of the environment variable as an endpoint reference.</param>
    /// <returns>A reference to the <see cref="IResourceBuilder{T}"/>.</returns>
    /// <remarks>
    /// <para>
    /// This overload allows you to pass endpoint URLs from other resources to the Flutter application
    /// at compile time.
    /// </para>
    /// </remarks>
    /// <example>
    /// Inject an API endpoint into a Flutter app:
    /// <code lang="csharp">
    /// var api = builder.AddProject&lt;Projects.ApiService&gt;("api");
    ///
    /// builder.AddFlutterApp("frontend", "../flutter-web")
    ///        .WithDartDefine("API_URL", api.GetEndpoint("http"));
    /// </code>
    /// </example>
    public static IResourceBuilder<FlutterAppResource> WithDartDefine(
        this IResourceBuilder<FlutterAppResource> builder,
        string name,
        EndpointReference value)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentException.ThrowIfNullOrEmpty(name);
        ArgumentNullException.ThrowIfNull(value);

        // Store for resolution at runtime
        builder.Resource.DeferredDartDefines.Add((name, value));

        return builder;
    }

    /// <summary>
    /// Loads compile-time environment variables from a file using <c>--dart-define-from-file</c>.
    /// </summary>
    /// <param name="builder">The resource builder.</param>
    /// <param name="filePath">The path to the environment file (.env or .json format), relative to the project directory.</param>
    /// <returns>A reference to the <see cref="IResourceBuilder{T}"/>.</returns>
    /// <remarks>
    /// <para>
    /// This method loads environment variables from a file at compile time using the
    /// <c>--dart-define-from-file</c> flag (requires Dart 3.7+). Supported formats:
    /// </para>
    /// <list type="bullet">
    /// <item><description><c>.env</c> files with KEY=VALUE pairs</description></item>
    /// <item><description><c>.json</c> files with a JSON object</description></item>
    /// </list>
    /// <para>
    /// These values can be accessed in Dart code using <c>String.fromEnvironment('NAME')</c>.
    /// </para>
    /// </remarks>
    /// <example>
    /// Load environment variables from a .env file:
    /// <code lang="csharp">
    /// builder.AddFlutterApp("frontend", "../flutter-web")
    ///        .WithDartDefineFromFile(".env.development");
    /// </code>
    /// </example>
    public static IResourceBuilder<FlutterAppResource> WithDartDefineFromFile(
        this IResourceBuilder<FlutterAppResource> builder,
        string filePath)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentException.ThrowIfNullOrEmpty(filePath);

        var fullPath = Path.IsPathRooted(filePath)
            ? filePath
            : Path.Combine(builder.Resource.WorkingDirectory, filePath);

        builder.Resource.AdditionalArgs.Add("--dart-define-from-file");
        builder.Resource.AdditionalArgs.Add(fullPath);

        return builder;
    }

    /// <summary>
    /// Configures the Flutter application to send OpenTelemetry data to the Aspire Dashboard.
    /// </summary>
    /// <param name="builder">The resource builder.</param>
    /// <returns>A reference to the <see cref="IResourceBuilder{T}"/>.</returns>
    /// <remarks>
    /// <para>
    /// This method configures the Flutter application to export OpenTelemetry telemetry data
    /// to the Aspire Dashboard. It works across both Flutter web and desktop platforms by:
    /// </para>
    /// <list type="bullet">
    /// <item><description>Setting standard OTEL environment variables (used by Flutter desktop apps via <c>Platform.environment</c>)</description></item>
    /// <item><description>Injecting OTEL configuration via <c>--dart-define</c> (used by Flutter web apps via <c>String.fromEnvironment</c>)</description></item>
    /// </list>
    /// <para>
    /// In your Flutter application, you'll need to:
    /// </para>
    /// <list type="number">
    /// <item><description>Add the <c>opentelemetry</c> package to your pubspec.yaml</description></item>
    /// <item><description>Configure the OTLP exporter using the injected environment variables</description></item>
    /// </list>
    /// </remarks>
    /// <example>
    /// Configure OpenTelemetry for a Flutter web application:
    /// <code lang="csharp">
    /// builder.AddFlutterApp("frontend", "../flutter-web")
    ///        .WithOtlpExporter();
    /// </code>
    /// In your Flutter/Dart code, access the configuration:
    /// <code lang="dart">
    /// // For web apps, use String.fromEnvironment
    /// const otlpEndpoint = String.fromEnvironment('OTEL_EXPORTER_OTLP_ENDPOINT');
    /// const otlpProtocol = String.fromEnvironment('OTEL_EXPORTER_OTLP_PROTOCOL');
    /// const serviceName = String.fromEnvironment('OTEL_SERVICE_NAME');
    ///
    /// // For desktop apps, use Platform.environment as a fallback
    /// final endpoint = otlpEndpoint.isNotEmpty
    ///     ? otlpEndpoint
    ///     : Platform.environment['OTEL_EXPORTER_OTLP_ENDPOINT'] ?? '';
    /// </code>
    /// </example>
    public static IResourceBuilder<FlutterAppResource> WithOtlpExporter(
        this IResourceBuilder<FlutterAppResource> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        // First, call the standard WithOtlpExporter to set environment variables
        // This handles desktop apps that can read Platform.environment
        OtlpConfigurationExtensions.AddOtlpEnvironment(
            builder.Resource,
            builder.ApplicationBuilder.Configuration,
            builder.ApplicationBuilder.Environment);

        // Store a flag so we can inject OTEL configuration at runtime
        // (Only for run mode - not publish mode)
        if (!builder.ApplicationBuilder.ExecutionContext.IsPublishMode)
        {
            var configuration = builder.ApplicationBuilder.Configuration;
            var (url, protocol) = ResolveOtlpEndpointInternal(configuration);

            // Inject OTEL configuration as dart-define arguments for web platform support
            builder.Resource.AdditionalArgs.Add("--dart-define");
            builder.Resource.AdditionalArgs.Add($"OTEL_EXPORTER_OTLP_ENDPOINT={url}");

            builder.Resource.AdditionalArgs.Add("--dart-define");
            builder.Resource.AdditionalArgs.Add($"OTEL_EXPORTER_OTLP_PROTOCOL={protocol}");

            builder.Resource.AdditionalArgs.Add("--dart-define");
            builder.Resource.AdditionalArgs.Add($"OTEL_SERVICE_NAME={builder.Resource.Name}");

            builder.Resource.AdditionalArgs.Add("--dart-define");
            builder.Resource.AdditionalArgs.Add("OTEL_TRACES_EXPORTER=otlp");

            builder.Resource.AdditionalArgs.Add("--dart-define");
            builder.Resource.AdditionalArgs.Add("OTEL_LOGS_EXPORTER=otlp");

            builder.Resource.AdditionalArgs.Add("--dart-define");
            builder.Resource.AdditionalArgs.Add("OTEL_METRICS_EXPORTER=otlp");
        }

        return builder;
    }

    private static (string Url, string Protocol) ResolveOtlpEndpointInternal(IConfiguration configuration)
    {
        const int DefaultOtlpPort = 18889;
        var defaultUrl = $"http://localhost:{DefaultOtlpPort}";

        // Check for gRPC endpoint first (preferred)
        var grpcUrl = configuration["ASPIRE_DASHBOARD_OTLP_GRPC_ENDPOINT_URL"]
            ?? configuration["DOTNET_DASHBOARD_OTLP_GRPC_ENDPOINT_URL"];

        // Check for HTTP endpoint
        var httpUrl = configuration["ASPIRE_DASHBOARD_OTLP_HTTP_ENDPOINT_URL"]
            ?? configuration["DOTNET_DASHBOARD_OTLP_HTTP_ENDPOINT_URL"];

        // Prefer gRPC over HTTP
        if (!string.IsNullOrEmpty(grpcUrl))
        {
            return (grpcUrl, "grpc");
        }
        else if (!string.IsNullOrEmpty(httpUrl))
        {
            return (httpUrl, "http/protobuf");
        }
        else
        {
            return (defaultUrl, "grpc");
        }
    }

    /// <summary>
    /// Configures the Flutter web application to use a specific browser for debugging.
    /// </summary>
    /// <param name="builder">The resource builder.</param>
    /// <param name="browser">The browser to use for debugging.</param>
    /// <returns>A reference to the <see cref="IResourceBuilder{T}"/>.</returns>
    /// <remarks>
    /// By default, Flutter uses Chrome for web development. Use this method to specify
    /// a different browser. The browser must be installed on your system.
    /// </remarks>
    /// <example>
    /// Configure Flutter to use Edge for debugging:
    /// <code lang="csharp">
    /// builder.AddFlutterApp("frontend", "../flutter-web")
    ///        .WithBrowser(FlutterBrowser.Edge);
    /// </code>
    /// </example>
    public static IResourceBuilder<FlutterAppResource> WithBrowser(
        this IResourceBuilder<FlutterAppResource> builder,
        FlutterBrowser browser)
    {
        ArgumentNullException.ThrowIfNull(builder);

        // Set the browser on the resource - it will be used as the device in AddFlutterApp args
        builder.Resource.Browser = browser;
        return builder;
    }

    /// <summary>
    /// Configures the Flutter web application to use headless mode (no browser window).
    /// </summary>
    /// <param name="builder">The resource builder.</param>
    /// <returns>A reference to the <see cref="IResourceBuilder{T}"/>.</returns>
    /// <remarks>
    /// <para>
    /// When headless mode is enabled, Flutter runs the web server without automatically
    /// opening a browser window. This is the default mode when no browser is specified.
    /// </para>
    /// <para>
    /// The application will be accessible at the configured HTTP endpoint. Use the
    /// Aspire dashboard to find the URL.
    /// </para>
    /// </remarks>
    /// <example>
    /// Run Flutter web app in headless mode:
    /// <code lang="csharp">
    /// builder.AddFlutterApp("frontend", "../flutter-web")
    ///        .WithHeadlessMode();
    /// </code>
    /// </example>
    public static IResourceBuilder<FlutterAppResource> WithHeadlessMode(
        this IResourceBuilder<FlutterAppResource> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        // Clear any browser setting - headless (web-server) is the default
        builder.Resource.Browser = null;
        return builder;
    }

    /// <summary>
    /// Configures the Flutter web application to use a specific port.
    /// </summary>
    /// <param name="builder">The resource builder.</param>
    /// <param name="port">The port number to use for the web server.</param>
    /// <returns>A reference to the <see cref="IResourceBuilder{T}"/>.</returns>
    /// <remarks>
    /// By default, Flutter web apps use a dynamically allocated port. Use this method
    /// to specify a fixed port for the web server.
    /// </remarks>
    /// <example>
    /// Configure Flutter to use port 3000:
    /// <code lang="csharp">
    /// builder.AddFlutterApp("frontend", "../flutter-web")
    ///        .WithWebPort(3000);
    /// </code>
    /// </example>
    public static IResourceBuilder<FlutterAppResource> WithWebPort(
        this IResourceBuilder<FlutterAppResource> builder,
        int port)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentOutOfRangeException.ThrowIfLessThan(port, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(port, 65535);

        // Find and update the existing "http" endpoint that was created by AddFlutterApp
        var endpoint = builder.Resource.Annotations.OfType<EndpointAnnotation>()
            .FirstOrDefault(e => e.Name == "http");

        if (endpoint is { } existingEndpoint)
        {
            // Set both Port (external/proxy) and TargetPort (what the process listens on)
            // This ensures static port assignment for YARP routing compatibility
            existingEndpoint.Port = port;
            existingEndpoint.TargetPort = port;
            // Disable Aspire proxy since Port == TargetPort for non-container resources
            existingEndpoint.IsProxied = false;
        }

        return builder;
    }

    /// <summary>
    /// Configures the Dart application to send OpenTelemetry data to the Aspire Dashboard.
    /// </summary>
    /// <param name="builder">The resource builder.</param>
    /// <returns>A reference to the <see cref="IResourceBuilder{T}"/>.</returns>
    /// <remarks>
    /// This method configures the Dart CLI application to export OpenTelemetry telemetry data
    /// to the Aspire Dashboard using standard OTEL environment variables. Dart CLI applications
    /// can access these via <c>Platform.environment</c>.
    /// </remarks>
    public static IResourceBuilder<DartAppResource> WithOtlpExporter(
        this IResourceBuilder<DartAppResource> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        OtlpConfigurationExtensions.AddOtlpEnvironment(
            builder.Resource,
            builder.ApplicationBuilder.Configuration,
            builder.ApplicationBuilder.Environment);

        return builder;
    }

    /// <summary>
    /// Configures the Dart/Flutter resource to skip automatic dependency installation.
    /// </summary>
    /// <typeparam name="T">The type of the resource.</typeparam>
    /// <param name="builder">The resource builder.</param>
    /// <returns>A reference to the <see cref="IResourceBuilder{T}"/>.</returns>
    /// <remarks>
    /// By default, <c>dart pub get</c> or <c>flutter pub get</c> is run automatically before
    /// starting the application. Use this method to skip this step if dependencies are already installed.
    /// </remarks>
    public static IResourceBuilder<T> WithoutPubGet<T>(this IResourceBuilder<T> builder)
        where T : ExecutableResource
    {
        ArgumentNullException.ThrowIfNull(builder);

        // Remove the installer resource if it exists
        var installerName = $"{builder.Resource.Name}-pub-get";
        
        var existingInstaller = builder.ApplicationBuilder.Resources
            .OfType<DartPubGetResource>()
            .FirstOrDefault(r => r.Name == installerName);
        
        if (existingInstaller is not null)
        {
            builder.ApplicationBuilder.Resources.Remove(existingInstaller);
            
            // Remove wait annotations pointing to this installer
            var waitAnnotations = builder.Resource.Annotations.OfType<WaitAnnotation>()
                .Where(w => w.Resource == existingInstaller)
                .ToList();
            
            foreach (var annotation in waitAnnotations)
            {
                builder.Resource.Annotations.Remove(annotation);
            }
        }

        return builder;
    }

    private static void AddDartPubGetInstaller(IResourceBuilder<DartAppResource> builder)
    {
        var installerName = $"{builder.Resource.Name}-pub-get";

        // Check if installer already exists
        var existingInstaller = builder.ApplicationBuilder.Resources
            .OfType<DartPubGetResource>()
            .FirstOrDefault(r => r.Name == installerName);
        
        if (existingInstaller is not null)
        {
            return;
        }

        var installer = new DartPubGetResource(installerName, "dart", builder.Resource.WorkingDirectory);
        var installerBuilder = builder.ApplicationBuilder.AddResource(installer)
            .WithArgs("pub", "get")
            .WithParentRelationship(builder.Resource)
            .ExcludeFromManifest();

        builder.WaitForCompletion(installerBuilder);
    }

    private static void AddFlutterPubGetInstaller(IResourceBuilder<FlutterAppResource> builder)
    {
        var installerName = $"{builder.Resource.Name}-pub-get";

        // Check if installer already exists
        var existingInstaller = builder.ApplicationBuilder.Resources
            .OfType<DartPubGetResource>()
            .FirstOrDefault(r => r.Name == installerName);
        
        if (existingInstaller is not null)
        {
            return;
        }

        var installer = new DartPubGetResource(installerName, "flutter", builder.Resource.WorkingDirectory);
        var installerBuilder = builder.ApplicationBuilder.AddResource(installer)
            .WithArgs("pub", "get")
            .WithParentRelationship(builder.Resource)
            .ExcludeFromManifest();

        builder.WaitForCompletion(installerBuilder);
    }

    private static string GetCurrentPlatform()
    {
        if (OperatingSystem.IsWindows())
        {
            return "windows";
        }
        else if (OperatingSystem.IsMacOS())
        {
            return "macos";
        }
        else if (OperatingSystem.IsLinux())
        {
            return "linux";
        }

        throw new PlatformNotSupportedException("Flutter desktop is only supported on Windows, macOS, and Linux.");
    }

    /// <summary>
    /// Adds Flutter interactive commands (hot reload, hot restart, etc.) to the Flutter resource.
    /// </summary>
    private static void AddFlutterInteractiveCommands(IResourceBuilder<FlutterAppResource> builder)
    {
        var resource = builder.Resource;

        // Add hot reload command
        builder.WithCommand(
            name: "flutter-hot-reload",
            displayName: "Hot Reload",
            executeCommand: async context =>
            {
                return await ExecuteDaemonCommand(resource, async client =>
                {
                    await client.HotReloadAsync();
                    return CommandResults.Success();
                });
            },
            commandOptions: new()
            {
                Description = "Reload code changes without losing state",
                IconName = "ArrowClockwise",
                IconVariant = IconVariant.Regular,
                IsHighlighted = true
            });

        // Add hot restart command
        builder.WithCommand(
            name: "flutter-hot-restart",
            displayName: "Hot Restart",
            executeCommand: async context =>
            {
                return await ExecuteDaemonCommand(resource, async client =>
                {
                    await client.HotRestartAsync();
                    return CommandResults.Success();
                });
            },
            commandOptions: new()
            {
                Description = "Restart the app, clearing all state",
                IconName = "ArrowCounterclockwise",
                IconVariant = IconVariant.Regular
            });

        // Add detach command
        builder.WithCommand(
            name: "flutter-detach",
            displayName: "Detach",
            executeCommand: async context =>
            {
                return await ExecuteDaemonCommand(resource, async client =>
                {
                    await client.DetachAsync();
                    return CommandResults.Success();
                });
            },
            commandOptions: new()
            {
                Description = "Detach from the app without stopping it",
                IconName = "PlugDisconnected",
                IconVariant = IconVariant.Regular
            });

        // Add stop command
        builder.WithCommand(
            name: "flutter-stop",
            displayName: "Stop App",
            executeCommand: async context =>
            {
                return await ExecuteDaemonCommand(resource, async client =>
                {
                    await client.StopAsync();
                    return CommandResults.Success();
                });
            },
            commandOptions: new()
            {
                Description = "Stop the Flutter app",
                IconName = "Stop",
                IconVariant = IconVariant.Regular,
                ConfirmationMessage = "Are you sure you want to stop the Flutter app?"
            });

        // Add start/restart command (for restarting after stop or full restart)
        builder.WithCommand(
            name: "flutter-start",
            displayName: "Start App",
            executeCommand: async context =>
            {
                // If daemon is still running, stop it first
                if (resource.DaemonClient != null && resource.Process != null && !resource.Process.HasExited)
                {
                    try
                    {
                        await resource.DaemonClient.StopAsync();
                        // Give it a moment to clean up
                        await Task.Delay(500, context.CancellationToken);
                    }
                    catch
                    {
                        // Ignore errors - we'll kill the process anyway
                    }

                    try
                    {
                        if (!resource.Process.HasExited)
                        {
                            resource.Process.Kill(entireProcessTree: true);
                        }
                    }
                    catch
                    {
                        // Ignore
                    }
                }

                // Get the eventing and services from the context
                var eventing = context.ServiceProvider.GetRequiredService<IDistributedApplicationEventing>();
                var loggerService = context.ServiceProvider.GetRequiredService<ResourceLoggerService>();
                var notificationService = context.ServiceProvider.GetRequiredService<ResourceNotificationService>();

                // Create a new InitializeResourceEvent to restart the daemon
                var initEvent = new InitializeResourceEvent(resource, eventing, loggerService, notificationService, context.ServiceProvider);

                try
                {
                    await FlutterDaemonManager.StartDaemonAsync(resource, initEvent, context.CancellationToken);
                    return CommandResults.Success();
                }
                catch (Exception ex)
                {
                    return CommandResults.Failure($"Failed to start Flutter app: {ex.Message}");
                }
            },
            commandOptions: new()
            {
                Description = "Start or restart the Flutter app",
                IconName = "Play",
                IconVariant = IconVariant.Regular
            });
    }

    private static Task<ExecuteCommandResult> ExecuteDaemonCommand(
        FlutterAppResource resource,
        Func<FlutterDaemonClient, Task<ExecuteCommandResult>> command)
    {
        if (resource.DaemonClient == null)
        {
            return Task.FromResult(CommandResults.Failure(
                "Flutter daemon client not available. The app may not have started yet."));
        }

        if (!resource.DaemonClient.IsReady)
        {
            return Task.FromResult(CommandResults.Failure(
                "Flutter app is not ready. Please wait for the app to finish starting."));
        }

        return command(resource.DaemonClient);
    }

    private static int GetAvailablePort()
    {
        // Find an available port by binding to port 0, which lets the OS assign one
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }

    /// <summary>
    /// Registers a shutdown handler to clean up the Flutter daemon when Aspire stops.
    /// </summary>
    private static void RegisterDaemonShutdown(IDistributedApplicationBuilder builder, FlutterAppResource resource)
    {
        // Use IHostApplicationLifetime to clean up when Aspire shuts down
        builder.Services.AddHostedService(sp =>
            new FlutterDaemonShutdownService(resource, sp.GetRequiredService<ILogger<FlutterDaemonShutdownService>>()));
    }
}

/// <summary>
/// Background service that handles cleanup of Flutter daemon processes when the host shuts down.
/// </summary>
internal sealed class FlutterDaemonShutdownService : IHostedService
{
    private readonly FlutterAppResource _resource;
    private readonly ILogger _logger;

    public FlutterDaemonShutdownService(FlutterAppResource resource, ILogger<FlutterDaemonShutdownService> logger)
    {
        _resource = resource;
        _logger = logger;
    }

    public Task StartAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Shutting down Flutter daemon for resource: {ResourceName}", _resource.Name);

        try
        {
            // Try to gracefully stop via daemon client
            if (_resource.DaemonClient is { } client)
            {
                await client.DisposeAsync();
            }

            // If process is still running, kill it
            if (_resource.Process is { HasExited: false } process)
            {
                _logger.LogInformation("Killing Flutter process {ProcessId} for resource: {ResourceName}", 
                    process.Id, _resource.Name);
                try
                {
                    process.Kill(entireProcessTree: true);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Error killing Flutter process for resource: {ResourceName}", _resource.Name);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error during Flutter daemon shutdown for resource: {ResourceName}", _resource.Name);
        }

        _logger.LogInformation("Flutter daemon shutdown complete for resource: {ResourceName}", _resource.Name);
    }
}
