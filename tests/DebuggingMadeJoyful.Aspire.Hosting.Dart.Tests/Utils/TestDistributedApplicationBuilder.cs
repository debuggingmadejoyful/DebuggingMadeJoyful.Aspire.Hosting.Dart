// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Microsoft.Extensions.Configuration;
using DebuggingMadeJoyful.Aspire.Hosting.Dart;

namespace DebuggingMadeJoyful.Aspire.Hosting.Dart.Tests.Utils;

/// <summary>
/// A simple test builder that wraps DistributedApplication.CreateBuilder() for standalone testing.
/// </summary>
public sealed class TestDistributedApplicationBuilder : IDisposable
{
    private readonly IDistributedApplicationBuilder _builder;
    private bool _disposed;

    private TestDistributedApplicationBuilder()
    {
        _builder = DistributedApplication.CreateBuilder(new DistributedApplicationOptions
        {
            DisableDashboard = true,
            AssemblyName = typeof(TestDistributedApplicationBuilder).Assembly.FullName
        });
    }

    public static TestDistributedApplicationBuilder Create() => new();

    public TestDistributedApplicationBuilder WithTestAndResourceLogging(ITestOutputHelper? outputHelper = null)
    {
        // No-op for standalone - just return this for fluent chaining
        return this;
    }

    public IConfigurationManager Configuration => _builder.Configuration;

    public IResourceBuilder<DartAppResource> AddDartApp(string name, string projectDirectory, string? entrypoint = null, string[]? args = null)
    {
        return _builder.AddDartApp(name, projectDirectory, entrypoint ?? "bin/main.dart", args);
    }

    public IResourceBuilder<FlutterAppResource> AddFlutterApp(string name, string projectDirectory, string[]? args = null)
    {
        return _builder.AddFlutterApp(name, projectDirectory, args);
    }

    public IResourceBuilder<FlutterAppResource> AddFlutterDesktopApp(string name, string projectDirectory, string? platform = null, string[]? args = null)
    {
        return _builder.AddFlutterDesktopApp(name, projectDirectory, platform, args);
    }

    public IResourceBuilder<IResourceWithConnectionString> AddConnectionString(string name)
    {
        return _builder.AddConnectionString(name);
    }

    public IResourceBuilder<ContainerResource> AddContainer(string name, string image)
    {
        return _builder.AddContainer(name, image);
    }

    public DistributedApplication Build() => _builder.Build();

    public void Dispose()
    {
        if (!_disposed)
        {
            _disposed = true;
        }
    }
}
