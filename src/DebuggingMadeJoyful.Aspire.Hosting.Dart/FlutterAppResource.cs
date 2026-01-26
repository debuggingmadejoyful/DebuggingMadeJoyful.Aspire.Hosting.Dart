// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Diagnostics;
using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;

namespace DebuggingMadeJoyful.Aspire.Hosting.Dart;

/// <summary>
/// Represents a Flutter application resource in the distributed application model.
/// </summary>
/// <remarks>
/// <para>
/// This resource allows Flutter applications (web, desktop) to run as part of a distributed application.
/// Flutter apps run using the Flutter Daemon Protocol (<c>--machine</c> flag) which enables JSON-RPC 
/// communication for hot reload, hot restart, and other interactive commands from the Aspire Dashboard.
/// </para>
/// <para>
/// Flutter applications can expose HTTP endpoints for web applications, and participate
/// in service discovery like other Aspire resources.
/// </para>
/// <para>
/// This resource supports various Flutter execution modes:
/// <list type="bullet">
/// <item>Flutter Web applications (via <c>flutter run -d web-server</c>)</item>
/// <item>Flutter Desktop applications (Windows, macOS, Linux)</item>
/// </list>
/// </para>
/// </remarks>
/// <example>
/// Add a Flutter web application:
/// <code lang="csharp">
/// var builder = DistributedApplication.CreateBuilder(args);
/// 
/// var flutter = builder.AddFlutterApp("frontend", "../flutter-web")
///     .WithHttpEndpoint(port: 8080);
/// 
/// builder.Build().Run();
/// </code>
/// </example>
/// <param name="name">The name of the resource in the application model.</param>
/// <param name="workingDirectory">
/// The working directory for the Flutter application. This is typically the root directory
/// of your Flutter project containing pubspec.yaml.
/// </param>
public class FlutterAppResource(string name, string workingDirectory)
    : Resource(name), IResourceWithServiceDiscovery, IResourceWithEnvironment, IResourceWithEndpoints, IResourceWithWaitSupport
{
    /// <summary>
    /// Gets the working directory for the Flutter application.
    /// </summary>
    public string WorkingDirectory { get; } = workingDirectory ?? throw new ArgumentNullException(nameof(workingDirectory));

    /// <summary>
    /// Gets or sets the browser to use for Flutter web applications.
    /// When set, uses the browser directly as the device (-d chrome, -d edge).
    /// When null, uses web-server for headless mode.
    /// </summary>
    internal FlutterBrowser? Browser { get; set; }

    /// <summary>
    /// Gets or sets the target platform for Flutter desktop applications.
    /// </summary>
    internal string? TargetPlatform { get; set; }

    /// <summary>
    /// Gets or sets additional command-line arguments to pass to Flutter.
    /// </summary>
    internal List<string> AdditionalArgs { get; } = [];

    /// <summary>
    /// Gets deferred dart-define values that need to be resolved at runtime.
    /// </summary>
    internal List<(string Name, object Value)> DeferredDartDefines { get; } = [];

    /// <summary>
    /// Gets or sets the Flutter daemon client for communicating with the running app.
    /// </summary>
    /// <remarks>
    /// This is populated when the app starts. Use this to send commands like hot reload, 
    /// hot restart, and stop.
    /// </remarks>
    internal FlutterDaemonClient? DaemonClient { get; set; }

    /// <summary>
    /// Gets or sets the Flutter process managed by this resource.
    /// </summary>
    internal Process? Process { get; set; }
}
