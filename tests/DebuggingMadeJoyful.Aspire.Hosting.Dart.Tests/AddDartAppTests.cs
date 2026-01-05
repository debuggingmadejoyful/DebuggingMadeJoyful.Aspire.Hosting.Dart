// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using DebuggingMadeJoyful.Aspire.Hosting.Dart;
using DebuggingMadeJoyful.Aspire.Hosting.Dart.Tests.Utils;
using Microsoft.Extensions.DependencyInjection;

namespace DebuggingMadeJoyful.Aspire.Hosting.Dart.Tests;

/// <summary>
/// Standalone tests for Aspire.Hosting.Dart package.
/// These tests verify the public API and resource configuration without requiring
/// Aspire's internal test infrastructure (ExecutionConfigurationBuilder, etc.).
/// </summary>
public class AddDartAppTests(ITestOutputHelper outputHelper)
{
    #region AddDartApp Resource Properties Tests

    [Fact]
    public void AddDartApp_CreatesResourceWithCorrectProperties()
    {
        using var builder = TestDistributedApplicationBuilder.Create().WithTestAndResourceLogging(outputHelper);
        using var tempDir = new TestTempDirectory();

        builder.AddDartApp("dart-api", tempDir.Path);

        var app = builder.Build();
        var appModel = app.Services.GetRequiredService<DistributedApplicationModel>();
        var dartResource = appModel.Resources.OfType<DartAppResource>().Single();

        Assert.Equal("dart-api", dartResource.Name);
        Assert.Equal("dart", dartResource.Command);
        Assert.Equal(tempDir.Path, dartResource.WorkingDirectory);
    }

    [Fact]
    public void AddDartApp_WithEntrypoint_CreatesResource()
    {
        using var builder = TestDistributedApplicationBuilder.Create().WithTestAndResourceLogging(outputHelper);
        using var tempDir = new TestTempDirectory();

        builder.AddDartApp("dart-api", tempDir.Path, "bin/server.dart");

        var app = builder.Build();
        var dartResource = app.Services.GetRequiredService<DistributedApplicationModel>()
            .Resources.OfType<DartAppResource>().Single();

        Assert.Equal("dart-api", dartResource.Name);
        // Verify the resource has argument callbacks registered
        Assert.NotEmpty(dartResource.Annotations.OfType<CommandLineArgsCallbackAnnotation>());
    }

    [Fact]
    public void AddDartApp_WithArgs_RegistersArgumentCallbacks()
    {
        using var builder = TestDistributedApplicationBuilder.Create().WithTestAndResourceLogging(outputHelper);
        using var tempDir = new TestTempDirectory();

        builder.AddDartApp("dart-api", tempDir.Path, "bin/server.dart", ["--port", "8080"]);

        var app = builder.Build();
        var dartResource = app.Services.GetRequiredService<DistributedApplicationModel>()
            .Resources.OfType<DartAppResource>().Single();

        Assert.NotEmpty(dartResource.Annotations.OfType<CommandLineArgsCallbackAnnotation>());
    }

    [Fact]
    public void AddDartApp_HasOtlpExporterAnnotation()
    {
        using var builder = TestDistributedApplicationBuilder.Create().WithTestAndResourceLogging(outputHelper);
        using var tempDir = new TestTempDirectory();

        builder.AddDartApp("dart-api", tempDir.Path);

        var app = builder.Build();
        var dartResource = app.Services.GetRequiredService<DistributedApplicationModel>()
            .Resources.OfType<DartAppResource>().Single();

        var otlpAnnotation = dartResource.Annotations.OfType<OtlpExporterAnnotation>().SingleOrDefault();
        Assert.NotNull(otlpAnnotation);
    }

    [Fact]
    public void AddDartApp_HasDartIcon()
    {
        using var builder = TestDistributedApplicationBuilder.Create().WithTestAndResourceLogging(outputHelper);
        using var tempDir = new TestTempDirectory();

        builder.AddDartApp("dart-api", tempDir.Path);

        var app = builder.Build();
        var dartResource = app.Services.GetRequiredService<DistributedApplicationModel>()
            .Resources.OfType<DartAppResource>().Single();

        var iconAnnotation = dartResource.Annotations.OfType<ResourceIconAnnotation>().FirstOrDefault();
        Assert.NotNull(iconAnnotation);
        Assert.Equal("CodeDart", iconAnnotation.IconName);
    }

    #endregion

    #region AddFlutterApp Resource Properties Tests

    [Fact]
    public void AddFlutterApp_CreatesResourceWithCorrectProperties()
    {
        using var builder = TestDistributedApplicationBuilder.Create().WithTestAndResourceLogging(outputHelper);
        using var tempDir = new TestTempDirectory();

        builder.AddFlutterApp("flutter-web", tempDir.Path);

        var app = builder.Build();
        var appModel = app.Services.GetRequiredService<DistributedApplicationModel>();
        var flutterResource = appModel.Resources.OfType<FlutterAppResource>().Single();

        Assert.Equal("flutter-web", flutterResource.Name);
        Assert.Equal("flutter", flutterResource.Command);
        Assert.Equal(tempDir.Path, flutterResource.WorkingDirectory);
    }

    [Fact]
    public void AddFlutterApp_HasOtlpExporterAnnotation()
    {
        using var builder = TestDistributedApplicationBuilder.Create().WithTestAndResourceLogging(outputHelper);
        using var tempDir = new TestTempDirectory();

        builder.AddFlutterApp("flutter-web", tempDir.Path);

        var app = builder.Build();
        var flutterResource = app.Services.GetRequiredService<DistributedApplicationModel>()
            .Resources.OfType<FlutterAppResource>().Single();

        var otlpAnnotation = flutterResource.Annotations.OfType<OtlpExporterAnnotation>().SingleOrDefault();
        Assert.NotNull(otlpAnnotation);
    }

    [Fact]
    public void AddFlutterApp_HasHttpEndpoint()
    {
        using var builder = TestDistributedApplicationBuilder.Create().WithTestAndResourceLogging(outputHelper);
        using var tempDir = new TestTempDirectory();

        builder.AddFlutterApp("flutter-web", tempDir.Path);

        var app = builder.Build();
        var flutterResource = app.Services.GetRequiredService<DistributedApplicationModel>()
            .Resources.OfType<FlutterAppResource>().Single();

        var endpoints = flutterResource.Annotations.OfType<EndpointAnnotation>();
        Assert.Contains(endpoints, e => e.Name == "http");
    }

    [Fact]
    public void AddFlutterApp_HasFlutterIcon()
    {
        using var builder = TestDistributedApplicationBuilder.Create().WithTestAndResourceLogging(outputHelper);
        using var tempDir = new TestTempDirectory();

        builder.AddFlutterApp("flutter-web", tempDir.Path);

        var app = builder.Build();
        var flutterResource = app.Services.GetRequiredService<DistributedApplicationModel>()
            .Resources.OfType<FlutterAppResource>().Single();

        var iconAnnotation = flutterResource.Annotations.OfType<ResourceIconAnnotation>().FirstOrDefault();
        Assert.NotNull(iconAnnotation);
        Assert.Equal("CodeFlutter", iconAnnotation.IconName);
    }

    #endregion

    #region AddFlutterDesktopApp Tests

    [Fact]
    public void AddFlutterDesktopApp_CreatesResourceWithCorrectProperties()
    {
        using var builder = TestDistributedApplicationBuilder.Create().WithTestAndResourceLogging(outputHelper);
        using var tempDir = new TestTempDirectory();

        builder.AddFlutterDesktopApp("flutter-desktop", tempDir.Path, "windows");

        var app = builder.Build();
        var appModel = app.Services.GetRequiredService<DistributedApplicationModel>();
        var flutterResource = appModel.Resources.OfType<FlutterAppResource>().Single();

        Assert.Equal("flutter-desktop", flutterResource.Name);
        Assert.Equal("flutter", flutterResource.Command);
        Assert.Equal(tempDir.Path, flutterResource.WorkingDirectory);
    }

    [Fact]
    public void AddFlutterDesktopApp_RegistersArguments()
    {
        using var builder = TestDistributedApplicationBuilder.Create().WithTestAndResourceLogging(outputHelper);
        using var tempDir = new TestTempDirectory();

        builder.AddFlutterDesktopApp("flutter-desktop", tempDir.Path, "windows");

        var app = builder.Build();
        var flutterResource = app.Services.GetRequiredService<DistributedApplicationModel>()
            .Resources.OfType<FlutterAppResource>().Single();

        Assert.NotEmpty(flutterResource.Annotations.OfType<CommandLineArgsCallbackAnnotation>());
    }

    #endregion

    #region WithDartDefine Tests

    [Fact]
    public void WithDartDefine_RegistersArgumentCallback()
    {
        using var builder = TestDistributedApplicationBuilder.Create().WithTestAndResourceLogging(outputHelper);
        using var tempDir = new TestTempDirectory();

        builder.AddFlutterApp("flutter-web", tempDir.Path)
            .WithDartDefine("API_KEY", "secret123");

        var app = builder.Build();
        var flutterResource = app.Services.GetRequiredService<DistributedApplicationModel>()
            .Resources.OfType<FlutterAppResource>().Single();

        // Verify the argument callback was registered
        Assert.NotEmpty(flutterResource.Annotations.OfType<CommandLineArgsCallbackAnnotation>());
    }

    [Fact]
    public void WithDartDefine_MultipleDefines_RegistersMultipleCallbacks()
    {
        using var builder = TestDistributedApplicationBuilder.Create().WithTestAndResourceLogging(outputHelper);
        using var tempDir = new TestTempDirectory();

        builder.AddFlutterApp("flutter-web", tempDir.Path)
            .WithDartDefine("KEY1", "value1")
            .WithDartDefine("KEY2", "value2");

        var app = builder.Build();
        var flutterResource = app.Services.GetRequiredService<DistributedApplicationModel>()
            .Resources.OfType<FlutterAppResource>().Single();

        // Should have multiple argument callbacks registered
        var callbacks = flutterResource.Annotations.OfType<CommandLineArgsCallbackAnnotation>();
        Assert.True(callbacks.Count() >= 2);
    }

    [Fact]
    public void WithDartDefine_WithReferenceExpression_RegistersCallback()
    {
        using var builder = TestDistributedApplicationBuilder.Create().WithTestAndResourceLogging(outputHelper);
        using var tempDir = new TestTempDirectory();

        var value = ReferenceExpression.Create($"dynamic-value");
        builder.AddFlutterApp("flutter-web", tempDir.Path)
            .WithDartDefine("DYNAMIC_KEY", value);

        var app = builder.Build();
        var flutterResource = app.Services.GetRequiredService<DistributedApplicationModel>()
            .Resources.OfType<FlutterAppResource>().Single();

        Assert.NotEmpty(flutterResource.Annotations.OfType<CommandLineArgsCallbackAnnotation>());
    }

    #endregion

    #region WithDartDefineFromFile Tests

    [Fact]
    public void WithDartDefineFromFile_RegistersArgumentCallback()
    {
        using var builder = TestDistributedApplicationBuilder.Create().WithTestAndResourceLogging(outputHelper);
        using var tempDir = new TestTempDirectory();

        builder.AddFlutterApp("flutter-web", tempDir.Path)
            .WithDartDefineFromFile(".env");

        var app = builder.Build();
        var flutterResource = app.Services.GetRequiredService<DistributedApplicationModel>()
            .Resources.OfType<FlutterAppResource>().Single();

        Assert.NotEmpty(flutterResource.Annotations.OfType<CommandLineArgsCallbackAnnotation>());
    }

    #endregion

    #region WithBrowser Tests

    [Fact]
    public void WithBrowser_RegistersArgumentCallback()
    {
        using var builder = TestDistributedApplicationBuilder.Create().WithTestAndResourceLogging(outputHelper);
        using var tempDir = new TestTempDirectory();

        builder.AddFlutterApp("flutter-web", tempDir.Path)
            .WithBrowser(FlutterBrowser.Chrome);

        var app = builder.Build();
        var flutterResource = app.Services.GetRequiredService<DistributedApplicationModel>()
            .Resources.OfType<FlutterAppResource>().Single();

        Assert.NotEmpty(flutterResource.Annotations.OfType<CommandLineArgsCallbackAnnotation>());
    }

    [Theory]
    [InlineData(FlutterBrowser.Chrome)]
    [InlineData(FlutterBrowser.Edge)]
    [InlineData(FlutterBrowser.Firefox)]
    public void WithBrowser_SupportsDifferentBrowsers(FlutterBrowser browser)
    {
        using var builder = TestDistributedApplicationBuilder.Create().WithTestAndResourceLogging(outputHelper);
        using var tempDir = new TestTempDirectory();

        builder.AddFlutterApp("flutter-web", tempDir.Path)
            .WithBrowser(browser);

        var app = builder.Build();
        var flutterResource = app.Services.GetRequiredService<DistributedApplicationModel>()
            .Resources.OfType<FlutterAppResource>().Single();

        Assert.NotEmpty(flutterResource.Annotations.OfType<CommandLineArgsCallbackAnnotation>());
    }

    #endregion

    #region WithHeadlessMode Tests

    [Fact]
    public void WithHeadlessMode_RegistersArgumentCallback()
    {
        using var builder = TestDistributedApplicationBuilder.Create().WithTestAndResourceLogging(outputHelper);
        using var tempDir = new TestTempDirectory();

        builder.AddFlutterApp("flutter-web", tempDir.Path)
            .WithHeadlessMode();

        var app = builder.Build();
        var flutterResource = app.Services.GetRequiredService<DistributedApplicationModel>()
            .Resources.OfType<FlutterAppResource>().Single();

        Assert.NotEmpty(flutterResource.Annotations.OfType<CommandLineArgsCallbackAnnotation>());
    }

    [Fact]
    public void WithHeadlessMode_CanBeCombinedWithOtherOptions()
    {
        using var builder = TestDistributedApplicationBuilder.Create().WithTestAndResourceLogging(outputHelper);
        using var tempDir = new TestTempDirectory();

        builder.AddFlutterApp("flutter-web", tempDir.Path)
            .WithHeadlessMode()
            .WithDartDefine("API_URL", "http://localhost:5000");

        var app = builder.Build();
        var flutterResource = app.Services.GetRequiredService<DistributedApplicationModel>()
            .Resources.OfType<FlutterAppResource>().Single();

        // Should have multiple callbacks registered
        var callbacks = flutterResource.Annotations.OfType<CommandLineArgsCallbackAnnotation>();
        Assert.True(callbacks.Count() >= 2);
    }

    #endregion

    #region WithWebPort Tests

    [Fact]
    public void WithWebPort_SetsEndpointPort()
    {
        using var builder = TestDistributedApplicationBuilder.Create().WithTestAndResourceLogging(outputHelper);
        using var tempDir = new TestTempDirectory();

        builder.AddFlutterApp("flutter-web", tempDir.Path)
            .WithWebPort(3000);

        var app = builder.Build();
        var flutterResource = app.Services.GetRequiredService<DistributedApplicationModel>()
            .Resources.OfType<FlutterAppResource>().Single();

        var endpoint = flutterResource.Annotations.OfType<EndpointAnnotation>().Single(e => e.Name == "http");
        Assert.Equal(3000, endpoint.Port);
    }

    [Theory]
    [InlineData(8080)]
    [InlineData(3000)]
    [InlineData(5000)]
    public void WithWebPort_UsesSpecifiedPort(int port)
    {
        using var builder = TestDistributedApplicationBuilder.Create().WithTestAndResourceLogging(outputHelper);
        using var tempDir = new TestTempDirectory();

        builder.AddFlutterApp("flutter-web", tempDir.Path)
            .WithWebPort(port);

        var app = builder.Build();
        var flutterResource = app.Services.GetRequiredService<DistributedApplicationModel>()
            .Resources.OfType<FlutterAppResource>().Single();

        var endpoint = flutterResource.Annotations.OfType<EndpointAnnotation>().Single(e => e.Name == "http");
        Assert.Equal(port, endpoint.Port);
    }

    #endregion

    #region Service Discovery Tests

    [Fact]
    public void DartApp_SupportsServiceDiscovery()
    {
        using var builder = TestDistributedApplicationBuilder.Create().WithTestAndResourceLogging(outputHelper);
        using var tempDir = new TestTempDirectory();

        var connectionString = builder.AddConnectionString("connectionString");
        builder.Configuration["ConnectionStrings:connectionString"] = "test-connection-string";

        builder.AddDartApp("dart-api", tempDir.Path)
            .WithReference(connectionString);

        var app = builder.Build();
        var dartResource = app.Services.GetRequiredService<DistributedApplicationModel>()
            .Resources.OfType<DartAppResource>().Single();

        // Verify environment callback was registered
        Assert.NotEmpty(dartResource.Annotations.OfType<EnvironmentCallbackAnnotation>());
    }

    [Fact]
    public void FlutterApp_SupportsServiceDiscovery()
    {
        using var builder = TestDistributedApplicationBuilder.Create().WithTestAndResourceLogging(outputHelper);
        using var tempDir = new TestTempDirectory();

        var connectionString = builder.AddConnectionString("connectionString");
        builder.Configuration["ConnectionStrings:connectionString"] = "test-connection-string";

        builder.AddFlutterApp("flutter-web", tempDir.Path)
            .WithReference(connectionString);

        var app = builder.Build();
        var flutterResource = app.Services.GetRequiredService<DistributedApplicationModel>()
            .Resources.OfType<FlutterAppResource>().Single();

        // Verify environment callback was registered
        Assert.NotEmpty(flutterResource.Annotations.OfType<EnvironmentCallbackAnnotation>());
    }

    #endregion
}
