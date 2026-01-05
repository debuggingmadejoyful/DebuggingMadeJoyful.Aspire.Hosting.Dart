// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Aspire.Hosting.ApplicationModel;

namespace DebuggingMadeJoyful.Aspire.Hosting.Dart;

/// <summary>
/// Represents a resource that runs <c>dart pub get</c> or <c>flutter pub get</c> to install dependencies.
/// </summary>
/// <remarks>
/// This resource is automatically created when adding a Dart or Flutter application
/// if a <c>pubspec.yaml</c> file is present in the project directory.
/// </remarks>
/// <param name="name">The name of the resource.</param>
/// <param name="command">The command to execute (dart or flutter).</param>
/// <param name="workingDirectory">The working directory for the command.</param>
public class DartPubGetResource(string name, string command, string workingDirectory)
    : ExecutableResource(name, command, workingDirectory);
