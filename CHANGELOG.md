# Changelog

All notable changes to DebuggingMadeJoyful.Aspire.Hosting.Dart will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added
- **Flutter Daemon Protocol Integration**: Flutter apps now use the `--machine` flag for JSON-RPC communication, enabling reliable hot reload/restart from the Aspire Dashboard
- **Start App Command**: New dashboard command to start or restart Flutter apps after they've been stopped
- **Improved Process Management**: Flutter apps are now managed directly by the integration, with proper lifecycle handling

### Changed
- Interactive commands (Hot Reload, Hot Restart, Stop, Detach) now work reliably via the Flutter Daemon Protocol
- `FlutterAppResource` now extends `Resource` instead of `ExecutableResource` for better process control
- Removed `WithFlutterInteractiveCommands()` - commands are now included automatically for all Flutter apps

### Fixed
- Hot reload and hot restart commands now work correctly (previously failed due to stdin limitations)
- Flutter executable resolution on Windows (properly finds `flutter.bat` in PATH)
- Endpoint allocation for custom resource types

## [1.0.0] - 2026-01-05

### Added
- Initial release of DebuggingMadeJoyful.Aspire.Hosting.Dart
- `AddDartApp()` - Add Dart CLI applications to Aspire AppHost
- `AddFlutterApp()` - Add Flutter web applications to Aspire AppHost
- `AddFlutterDesktopApp()` - Add Flutter desktop applications (Windows/macOS/Linux)
- `WithDartDefine()` - Inject compile-time configuration via `--dart-define` flags
- `WithDartDefineFromFile()` - Load configuration from .env or .json files
- `WithOtlpExporter()` - Automatic OpenTelemetry integration for observability
- `WithBrowser()` - Configure which browser to use for Flutter web (Chrome, Edge, Firefox)
- `WithHeadlessMode()` - Run Flutter web in headless mode for CI/CD scenarios
- `WithWebPort()` - Configure specific port for Flutter web applications
- `WithoutPubGet()` - Skip automatic dependency installation
- Automatic `dart pub get` / `flutter pub get` when `pubspec.yaml` exists
- Full service discovery support via `WithReference`
- Comprehensive documentation and examples
- 72 unit tests covering all public APIs

### Supported Platforms
- Windows, macOS, Linux
- Dart SDK 3.0+
- Flutter SDK 3.0+
- .NET 8.0
- Aspire.Hosting 13.1.0+

## [Planned Features]
- Support for Flutter Android/iOS apps when Aspire adds mobile device support
- Enhanced browser detection and configuration
- Integration with Flutter DevTools
