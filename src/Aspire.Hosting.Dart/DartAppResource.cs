// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Aspire.Hosting.ApplicationModel;

namespace Aspire.Hosting.Dart;

/// <summary>
/// Represents a Dart application resource in the distributed application model.
/// </summary>
/// <remarks>
/// <para>
/// This resource allows Dart applications (scripts, servers, CLI tools) to run as part
/// of a distributed application. The resource manages the Dart executable, working directory,
/// and lifecycle of the Dart application.
/// </para>
/// <para>
/// Dart applications can expose HTTP endpoints, communicate with other services, and participate
/// in service discovery like other Aspire resources.
/// </para>
/// </remarks>
/// <example>
/// Add a Dart web server application:
/// <code lang="csharp">
/// var builder = DistributedApplication.CreateBuilder(args);
/// 
/// var dartApi = builder.AddDartApp("api", "../dart-api", "bin/server.dart")
///     .WithHttpEndpoint(port: 8080);
/// 
/// builder.AddProject&lt;Projects.Frontend&gt;("frontend")
///     .WithReference(dartApi);
/// 
/// builder.Build().Run();
/// </code>
/// </example>
/// <param name="name">The name of the resource in the application model.</param>
/// <param name="command">The path to the Dart executable or command.</param>
/// <param name="workingDirectory">
/// The working directory for the Dart application. Dart scripts and packages
/// will be resolved relative to this directory. This is typically the root directory
/// of your Dart project containing pubspec.yaml.
/// </param>
public class DartAppResource(string name, string command, string workingDirectory)
    : ExecutableResource(name, command, workingDirectory), IResourceWithServiceDiscovery;
