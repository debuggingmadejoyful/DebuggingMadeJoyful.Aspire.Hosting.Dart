# Changelog

All notable changes to DebuggingMadeJoyful.Aspire.Hosting.Dart will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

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
- `WithFlutterInteractiveCommands()` - Add dashboard commands for hot reload, hot restart, etc.
- `WithoutPubGet()` - Skip automatic dependency installation
- Automatic `dart pub get` / `flutter pub get` when `pubspec.yaml` exists
- Full service discovery support via `WithReference`
- Comprehensive documentation and examples
- 74 unit tests covering all public APIs

### Supported Platforms
- Windows, macOS, Linux
- Dart SDK 3.0+
- Flutter SDK 3.0+
- .NET 8.0
- Aspire.Hosting 13.1.0+

### Known Limitations
- Interactive commands require stdin support not yet exposed in public Aspire API
- Users can work around this by typing commands in the terminal where AppHost runs

## [Unreleased]

### Planned Features
- Support for Flutter Android/iOS apps when Aspire adds mobile device support
- Enhanced browser detection and configuration
- Custom Flutter command arguments
- Integration with Flutter DevTools
