# DebuggingMadeJoyful.Aspire.Hosting.Dart

[![CI](https://github.com/debuggingmadejoyful/DebuggingMadeJoyful.Aspire.Hosting.Dart/actions/workflows/ci.yml/badge.svg)](https://github.com/debuggingmadejoyful/DebuggingMadeJoyful.Aspire.Hosting.Dart/actions/workflows/ci.yml)
[![Publish to NuGet](https://github.com/debuggingmadejoyful/DebuggingMadeJoyful.Aspire.Hosting.Dart/actions/workflows/publish.yml/badge.svg)](https://github.com/debuggingmadejoyful/DebuggingMadeJoyful.Aspire.Hosting.Dart/actions/workflows/publish.yml)
[![NuGet](https://img.shields.io/nuget/v/DebuggingMadeJoyful.Aspire.Hosting.Dart.svg)](https://www.nuget.org/packages/DebuggingMadeJoyful.Aspire.Hosting.Dart)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

A standalone NuGet package that provides .NET Aspire hosting integration for Dart and Flutter applications.

## Overview

This package enables you to run Dart and Flutter applications as part of your .NET Aspire application model. It provides extension methods to easily configure and run Dart CLI apps, Flutter web apps, and Flutter desktop apps alongside your other Aspire resources.

## Installation

```bash
dotnet add package DebuggingMadeJoyful.Aspire.Hosting.Dart
```

## Features

- **Dart CLI Applications**: Run Dart command-line applications with `AddDartApp`
- **Flutter Web Applications**: Run Flutter web apps with `AddFlutterApp`
- **Flutter Desktop Applications**: Run Flutter desktop apps (Windows/macOS/Linux) with `AddFlutterDesktopApp`
- **Environment Configuration**: Inject configuration via environment variables and `--dart-define` flags
- **OpenTelemetry Support**: Automatic OTEL configuration for observability
- **Automatic Dependency Installation**: Runs `dart pub get` / `flutter pub get` automatically when `pubspec.yaml` is present
- **Browser Configuration**: Choose which browser to launch Flutter web apps in (Chrome, Edge, Firefox)
- **Interactive Commands**: Hot reload, hot restart, and debugging commands in the Aspire Dashboard
- **Service Discovery**: Full support for Aspire service discovery and resource references

## Usage

### Basic Dart CLI App

```csharp
var builder = DistributedApplication.CreateBuilder(args);

var dartApi = builder.AddDartApp("dart-api", "../backend", "bin/server.dart");

builder.Build().Run();
```

### Flutter Web App

```csharp
var builder = DistributedApplication.CreateBuilder(args);

var api = builder.AddProject<Projects.MyApiService>("api");

var frontend = builder.AddFlutterApp("frontend", "../flutter-app")
    .WithDartDefine("API_URL", api.GetEndpoint("https"))
    .WithBrowser(FlutterBrowser.Chrome)
    .WithWebPort(5000);

builder.Build().Run();
```

### Flutter Desktop App

```csharp
var builder = DistributedApplication.CreateBuilder(args);

var desktop = builder.AddFlutterDesktopApp("desktop-app", "../flutter-app", "windows");

builder.Build().Run();
```

### Configuration Options

#### Dart Defines (Compile-time Configuration)

```csharp
builder.AddFlutterApp("frontend", "../flutter-app")
    .WithDartDefine("API_KEY", "secret123")
    .WithDartDefine("API_URL", api.GetEndpoint("https"))
    .WithDartDefineFromFile(".env");
```

#### Browser Selection

```csharp
builder.AddFlutterApp("frontend", "../flutter-app")
    .WithBrowser(FlutterBrowser.Chrome)  // or Edge, Firefox
    .WithHeadlessMode();  // Run without opening browser
```

#### Interactive Commands

Flutter applications support interactive commands for hot reload and debugging:

```csharp
builder.AddFlutterApp("frontend", "../flutter-app")
    .WithFlutterInteractiveCommands();
```

Available commands:
- **Hot Reload** (r): Reload code changes without losing app state
- **Hot Restart** (R): Restart the app and reload code changes
- **Clear Screen** (c): Clear the console output
- **List Commands** (h): Show available interactive commands

> **Note**: Interactive commands require stdin support, which is not currently exposed in the public Aspire API. Commands will show an error message explaining this limitation. As a workaround, users can type commands directly in the terminal where the AppHost is running.

#### Skip Automatic pub get

```csharp
builder.AddDartApp("dart-api", "../backend")
    .WithoutPubGet();
```

## Testing

The package includes **74 comprehensive tests** covering all public APIs and functionality. To run them:

```bash
cd tests/DebuggingMadeJoyful.Aspire.Hosting.Dart.Tests
dotnet test
```

All tests pass in the standalone package. These tests verify:
- Resource creation and configuration
- Public API parameter validation
- Annotations (OTEL, Icons, Endpoints)
- Fluent API chaining
- Service discovery integration
- All configuration options (dart-define, browser, web port, etc.)

## Development

This is a standalone package that references stable Aspire.Hosting NuGet packages (currently 13.1.0). It can be used with any .NET Aspire application without requiring the full Aspire repository.

### Building from Source

```bash
dotnet build src/DebuggingMadeJoyful.Aspire.Hosting.Dart/DebuggingMadeJoyful.Aspire.Hosting.Dart.csproj
```

### Packaging

```bash
dotnet pack src/DebuggingMadeJoyful.Aspire.Hosting.Dart/DebuggingMadeJoyful.Aspire.Hosting.Dart.csproj -o packages
```

## License

Licensed under the MIT License. See the LICENSE file for details.

## Contributing

Contributions are welcome! Please ensure all tests pass before submitting a pull request.

## Related Projects

- [.NET Aspire](https://github.com/dotnet/aspire) - The main .NET Aspire repository
- [Dart](https://dart.dev/) - The Dart programming language
- [Flutter](https://flutter.dev/) - Flutter framework for building multi-platform applications
