// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;

namespace DebuggingMadeJoyful.Aspire.Hosting.Dart;

/// <summary>
/// Represents a Flutter application resource in the distributed application model.
/// </summary>
/// <remarks>
/// <para>
/// This resource allows Flutter applications (web, desktop) to run as part of a distributed application.
/// The resource manages the Flutter executable, working directory, and lifecycle of the Flutter application.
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
/// <param name="command">The path to the Flutter executable or command.</param>
/// <param name="workingDirectory">
/// The working directory for the Flutter application. This is typically the root directory
/// of your Flutter project containing pubspec.yaml.
/// </param>
public class FlutterAppResource(string name, string command, string workingDirectory)
    : ExecutableResource(name, command, workingDirectory), IResourceWithServiceDiscovery
{
    /// <summary>
    /// Gets or sets the browser to use for Flutter web applications.
    /// When set, uses the browser directly as the device (-d chrome, -d edge).
    /// When null, uses web-server for headless mode.
    /// </summary>
    internal FlutterBrowser? Browser { get; set; }
}
