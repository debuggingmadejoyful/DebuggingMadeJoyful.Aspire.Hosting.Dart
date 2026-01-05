// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using DebuggingMadeJoyful.Aspire.Hosting.Dart;
using DebuggingMadeJoyful.Aspire.Hosting.Dart.Tests.Utils;

namespace DebuggingMadeJoyful.Aspire.Hosting.Dart.Tests;

public class DartPublicApiTests
{
    #region DartAppResource Constructor Tests

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CtorDartAppResourceShouldThrowWhenNameIsNullOrEmpty(bool isNull)
    {
        var name = isNull ? null! : string.Empty;
        const string command = "dart";
        const string workingDirectory = "/src/dart";

        var action = () => new DartAppResource(name, command, workingDirectory);

        var exception = isNull
            ? Assert.Throws<ArgumentNullException>(action)
            : Assert.Throws<ArgumentException>(action);
        Assert.Equal(nameof(name), exception.ParamName);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CtorDartAppResourceShouldThrowWhenCommandIsNullOrEmpty(bool isNull)
    {
        const string name = "dart-app";
        var command = isNull ? null! : string.Empty;
        const string workingDirectory = "/src/dart";

        var action = () => new DartAppResource(name, command, workingDirectory);

        var exception = isNull
            ? Assert.Throws<ArgumentNullException>(action)
            : Assert.Throws<ArgumentException>(action);
        Assert.Equal("command", exception.ParamName);
    }

    [Fact]
    public void CtorDartAppResourceShouldThrowWhenWorkingDirectoryIsNull()
    {
        const string name = "dart-app";
        const string command = "dart";

        var action = () => new DartAppResource(name, command, workingDirectory: null!);

        var exception = Assert.Throws<ArgumentNullException>(action);
        Assert.Equal("workingDirectory", exception.ParamName);
    }

    #endregion

    #region FlutterAppResource Constructor Tests

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CtorFlutterAppResourceShouldThrowWhenNameIsNullOrEmpty(bool isNull)
    {
        var name = isNull ? null! : string.Empty;
        const string command = "flutter";
        const string workingDirectory = "/src/flutter";

        var action = () => new FlutterAppResource(name, command, workingDirectory);

        var exception = isNull
            ? Assert.Throws<ArgumentNullException>(action)
            : Assert.Throws<ArgumentException>(action);
        Assert.Equal(nameof(name), exception.ParamName);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CtorFlutterAppResourceShouldThrowWhenCommandIsNullOrEmpty(bool isNull)
    {
        const string name = "flutter-app";
        var command = isNull ? null! : string.Empty;
        const string workingDirectory = "/src/flutter";

        var action = () => new FlutterAppResource(name, command, workingDirectory);

        var exception = isNull
            ? Assert.Throws<ArgumentNullException>(action)
            : Assert.Throws<ArgumentException>(action);
        Assert.Equal("command", exception.ParamName);
    }

    [Fact]
    public void CtorFlutterAppResourceShouldThrowWhenWorkingDirectoryIsNull()
    {
        const string name = "flutter-app";
        const string command = "flutter";

        var action = () => new FlutterAppResource(name, command, workingDirectory: null!);

        var exception = Assert.Throws<ArgumentNullException>(action);
        Assert.Equal("workingDirectory", exception.ParamName);
    }

    #endregion

    #region AddDartApp Tests

    [Fact]
    public void AddDartAppShouldThrowWhenBuilderIsNull()
    {
        IDistributedApplicationBuilder builder = null!;
        const string name = "dart-app";
        const string projectDirectory = "/src/dart";

        var action = () => builder.AddDartApp(name, projectDirectory);

        var exception = Assert.Throws<ArgumentNullException>(action);
        Assert.Equal(nameof(builder), exception.ParamName);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AddDartAppShouldThrowWhenNameIsNullOrEmpty(bool isNull)
    {
        using var builder = TestDistributedApplicationBuilder.Create();
        var name = isNull ? null! : string.Empty;
        const string projectDirectory = "/src/dart";

        var action = () => builder.AddDartApp(name, projectDirectory);

        var exception = isNull
            ? Assert.Throws<ArgumentNullException>(action)
            : Assert.Throws<ArgumentException>(action);
        Assert.Equal(nameof(name), exception.ParamName);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AddDartAppShouldThrowWhenProjectDirectoryIsNullOrEmpty(bool isNull)
    {
        using var builder = TestDistributedApplicationBuilder.Create();
        const string name = "dart-app";
        var projectDirectory = isNull ? null! : string.Empty;

        var action = () => builder.AddDartApp(name, projectDirectory);

        var exception = isNull
            ? Assert.Throws<ArgumentNullException>(action)
            : Assert.Throws<ArgumentException>(action);
        Assert.Equal(nameof(projectDirectory), exception.ParamName);
    }

    #endregion

    #region AddFlutterApp Tests

    [Fact]
    public void AddFlutterAppShouldThrowWhenBuilderIsNull()
    {
        IDistributedApplicationBuilder builder = null!;
        const string name = "flutter-app";
        const string projectDirectory = "/src/flutter";

        var action = () => builder.AddFlutterApp(name, projectDirectory);

        var exception = Assert.Throws<ArgumentNullException>(action);
        Assert.Equal(nameof(builder), exception.ParamName);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AddFlutterAppShouldThrowWhenNameIsNullOrEmpty(bool isNull)
    {
        using var builder = TestDistributedApplicationBuilder.Create();
        var name = isNull ? null! : string.Empty;
        const string projectDirectory = "/src/flutter";

        var action = () => builder.AddFlutterApp(name, projectDirectory);

        var exception = isNull
            ? Assert.Throws<ArgumentNullException>(action)
            : Assert.Throws<ArgumentException>(action);
        Assert.Equal(nameof(name), exception.ParamName);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AddFlutterAppShouldThrowWhenProjectDirectoryIsNullOrEmpty(bool isNull)
    {
        using var builder = TestDistributedApplicationBuilder.Create();
        const string name = "flutter-app";
        var projectDirectory = isNull ? null! : string.Empty;

        var action = () => builder.AddFlutterApp(name, projectDirectory);

        var exception = isNull
            ? Assert.Throws<ArgumentNullException>(action)
            : Assert.Throws<ArgumentException>(action);
        Assert.Equal(nameof(projectDirectory), exception.ParamName);
    }

    #endregion

    #region AddFlutterDesktopApp Tests

    [Fact]
    public void AddFlutterDesktopAppShouldThrowWhenBuilderIsNull()
    {
        IDistributedApplicationBuilder builder = null!;
        const string name = "flutter-desktop";
        const string projectDirectory = "/src/flutter";

        var action = () => builder.AddFlutterDesktopApp(name, projectDirectory);

        var exception = Assert.Throws<ArgumentNullException>(action);
        Assert.Equal(nameof(builder), exception.ParamName);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AddFlutterDesktopAppShouldThrowWhenNameIsNullOrEmpty(bool isNull)
    {
        using var builder = TestDistributedApplicationBuilder.Create();
        var name = isNull ? null! : string.Empty;
        const string projectDirectory = "/src/flutter";

        var action = () => builder.AddFlutterDesktopApp(name, projectDirectory);

        var exception = isNull
            ? Assert.Throws<ArgumentNullException>(action)
            : Assert.Throws<ArgumentException>(action);
        Assert.Equal(nameof(name), exception.ParamName);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AddFlutterDesktopAppShouldThrowWhenProjectDirectoryIsNullOrEmpty(bool isNull)
    {
        using var builder = TestDistributedApplicationBuilder.Create();
        const string name = "flutter-desktop";
        var projectDirectory = isNull ? null! : string.Empty;

        var action = () => builder.AddFlutterDesktopApp(name, projectDirectory);

        var exception = isNull
            ? Assert.Throws<ArgumentNullException>(action)
            : Assert.Throws<ArgumentException>(action);
        Assert.Equal(nameof(projectDirectory), exception.ParamName);
    }

    #endregion

    #region WithDartDefine Tests

    [Fact]
    public void WithDartDefineShouldThrowWhenBuilderIsNull()
    {
        IResourceBuilder<FlutterAppResource> builder = null!;
        const string name = "KEY";
        const string value = "value";

        var action = () => builder.WithDartDefine(name, value);

        var exception = Assert.Throws<ArgumentNullException>(action);
        Assert.Equal(nameof(builder), exception.ParamName);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void WithDartDefineShouldThrowWhenNameIsNullOrEmpty(bool isNull)
    {
        using var builder = TestDistributedApplicationBuilder.Create();
        var flutterApp = builder.AddFlutterApp("flutter-app", "/src/flutter");
        var name = isNull ? null! : string.Empty;
        const string value = "value";

        var action = () => flutterApp.WithDartDefine(name, value);

        var exception = isNull
            ? Assert.Throws<ArgumentNullException>(action)
            : Assert.Throws<ArgumentException>(action);
        Assert.Equal(nameof(name), exception.ParamName);
    }

    [Fact]
    public void WithDartDefineShouldThrowWhenValueIsNull()
    {
        using var builder = TestDistributedApplicationBuilder.Create();
        var flutterApp = builder.AddFlutterApp("flutter-app", "/src/flutter");
        const string name = "KEY";
        string value = null!;

        var action = () => flutterApp.WithDartDefine(name, value);

        var exception = Assert.Throws<ArgumentNullException>(action);
        Assert.Equal(nameof(value), exception.ParamName);
    }

    [Fact]
    public void WithDartDefineExpressionShouldThrowWhenBuilderIsNull()
    {
        IResourceBuilder<FlutterAppResource> builder = null!;
        const string name = "KEY";
        var value = ReferenceExpression.Create($"value");

        var action = () => builder.WithDartDefine(name, value);

        var exception = Assert.Throws<ArgumentNullException>(action);
        Assert.Equal(nameof(builder), exception.ParamName);
    }

    [Fact]
    public void WithDartDefineExpressionShouldThrowWhenValueIsNull()
    {
        using var builder = TestDistributedApplicationBuilder.Create();
        var flutterApp = builder.AddFlutterApp("flutter-app", "/src/flutter");
        const string name = "KEY";
        ReferenceExpression value = null!;

        var action = () => flutterApp.WithDartDefine(name, value);

        var exception = Assert.Throws<ArgumentNullException>(action);
        Assert.Equal(nameof(value), exception.ParamName);
    }

    [Fact]
    public void WithDartDefineEndpointShouldThrowWhenBuilderIsNull()
    {
        IResourceBuilder<FlutterAppResource> builder = null!;
        const string name = "KEY";

        using var tempBuilder = TestDistributedApplicationBuilder.Create();
        var project = tempBuilder.AddContainer("container", "image").WithHttpEndpoint();
        EndpointReference value = project.GetEndpoint("http");

        var action = () => builder.WithDartDefine(name, value);

        var exception = Assert.Throws<ArgumentNullException>(action);
        Assert.Equal(nameof(builder), exception.ParamName);
    }

    [Fact]
    public void WithDartDefineEndpointShouldThrowWhenValueIsNull()
    {
        using var builder = TestDistributedApplicationBuilder.Create();
        var flutterApp = builder.AddFlutterApp("flutter-app", "/src/flutter");
        const string name = "KEY";
        EndpointReference value = null!;

        var action = () => flutterApp.WithDartDefine(name, value);

        var exception = Assert.Throws<ArgumentNullException>(action);
        Assert.Equal(nameof(value), exception.ParamName);
    }

    #endregion

    #region WithDartDefineFromFile Tests

    [Fact]
    public void WithDartDefineFromFileShouldThrowWhenBuilderIsNull()
    {
        IResourceBuilder<FlutterAppResource> builder = null!;
        const string filePath = ".env";

        var action = () => builder.WithDartDefineFromFile(filePath);

        var exception = Assert.Throws<ArgumentNullException>(action);
        Assert.Equal(nameof(builder), exception.ParamName);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void WithDartDefineFromFileShouldThrowWhenFilePathIsNullOrEmpty(bool isNull)
    {
        using var builder = TestDistributedApplicationBuilder.Create();
        var flutterApp = builder.AddFlutterApp("flutter-app", "/src/flutter");
        var filePath = isNull ? null! : string.Empty;

        var action = () => flutterApp.WithDartDefineFromFile(filePath);

        var exception = isNull
            ? Assert.Throws<ArgumentNullException>(action)
            : Assert.Throws<ArgumentException>(action);
        Assert.Equal(nameof(filePath), exception.ParamName);
    }

    #endregion

    #region WithOtlpExporter Tests

    [Fact]
    public void WithOtlpExporterFlutterShouldThrowWhenBuilderIsNull()
    {
        IResourceBuilder<FlutterAppResource> builder = null!;

        Action action = () => builder.WithOtlpExporter();

        var exception = Assert.Throws<ArgumentNullException>(action);
        Assert.Equal(nameof(builder), exception.ParamName);
    }

    [Fact]
    public void WithOtlpExporterDartShouldThrowWhenBuilderIsNull()
    {
        IResourceBuilder<DartAppResource> builder = null!;

        Action action = () => builder.WithOtlpExporter();

        var exception = Assert.Throws<ArgumentNullException>(action);
        Assert.Equal(nameof(builder), exception.ParamName);
    }

    #endregion

    #region WithoutPubGet Tests

    [Fact]
    public void WithoutPubGetShouldThrowWhenBuilderIsNull()
    {
        IResourceBuilder<DartAppResource> builder = null!;

        Action action = () => builder.WithoutPubGet();

        var exception = Assert.Throws<ArgumentNullException>(action);
        Assert.Equal(nameof(builder), exception.ParamName);
    }

    #endregion

    #region WithBrowser Tests

    [Fact]
    public void WithBrowserShouldThrowWhenBuilderIsNull()
    {
        IResourceBuilder<FlutterAppResource> builder = null!;

        var action = () => builder.WithBrowser(FlutterBrowser.Chrome);

        var exception = Assert.Throws<ArgumentNullException>(action);
        Assert.Equal(nameof(builder), exception.ParamName);
    }

    #endregion

    #region WithHeadlessMode Tests

    [Fact]
    public void WithHeadlessModeShouldThrowWhenBuilderIsNull()
    {
        IResourceBuilder<FlutterAppResource> builder = null!;

        Action action = () => builder.WithHeadlessMode();

        var exception = Assert.Throws<ArgumentNullException>(action);
        Assert.Equal(nameof(builder), exception.ParamName);
    }

    #endregion

    #region WithWebPort Tests

    [Fact]
    public void WithWebPortShouldThrowWhenBuilderIsNull()
    {
        IResourceBuilder<FlutterAppResource> builder = null!;

        var action = () => builder.WithWebPort(3000);

        var exception = Assert.Throws<ArgumentNullException>(action);
        Assert.Equal(nameof(builder), exception.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void WithWebPortShouldThrowWhenPortIsTooLow(int port)
    {
        using var builder = TestDistributedApplicationBuilder.Create();
        var flutterApp = builder.AddFlutterApp("flutter-app", "/src/flutter");

        var action = () => flutterApp.WithWebPort(port);

        var exception = Assert.Throws<ArgumentOutOfRangeException>(action);
        Assert.Equal(nameof(port), exception.ParamName);
    }

    [Theory]
    [InlineData(65536)]
    [InlineData(70000)]
    public void WithWebPortShouldThrowWhenPortIsTooHigh(int port)
    {
        using var builder = TestDistributedApplicationBuilder.Create();
        var flutterApp = builder.AddFlutterApp("flutter-app", "/src/flutter");

        var action = () => flutterApp.WithWebPort(port);

        var exception = Assert.Throws<ArgumentOutOfRangeException>(action);
        Assert.Equal(nameof(port), exception.ParamName);
    }

    #endregion
}
