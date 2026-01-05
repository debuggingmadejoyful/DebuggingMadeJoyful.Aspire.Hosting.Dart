# Contributing to DebuggingMadeJoyful.Aspire.Hosting.Dart

Thank you for your interest in contributing! This document outlines how to contribute to the project.

## Getting Started

### Prerequisites

- .NET 8.0 SDK or later
- Dart SDK (for testing Dart applications)
- Flutter SDK (for testing Flutter applications)
- Git
- A code editor (Visual Studio, VS Code, or Rider recommended)

### Clone the Repository

```bash
git clone https://github.com/YOUR_USERNAME/DebuggingMadeJoyful.Aspire.Hosting.Dart.git
cd DebuggingMadeJoyful.Aspire.Hosting.Dart
```

## Building

Build the project:

```bash
dotnet build src/DebuggingMadeJoyful.Aspire.Hosting.Dart/DebuggingMadeJoyful.Aspire.Hosting.Dart.csproj
```

## Testing

Run all tests:

```bash
dotnet test tests/DebuggingMadeJoyful.Aspire.Hosting.Dart.Tests/DebuggingMadeJoyful.Aspire.Hosting.Dart.Tests.csproj
```

All tests should pass before submitting a pull request.

## Making Changes

### 1. Create a Branch

```bash
git checkout -b feature/your-feature-name
```

Use descriptive branch names:
- `feature/add-something` for new features
- `fix/fix-something` for bug fixes
- `docs/improve-something` for documentation

### 2. Follow Code Style

- Use C# coding conventions
- Enable nullable reference types
- Add XML documentation comments for public APIs
- Keep methods focused and concise
- Follow existing patterns in the codebase

### 3. Write Tests

For new features:
- Add tests to verify the feature works correctly
- Test both success and error cases
- Follow existing test patterns in `tests/DebuggingMadeJoyful.Aspire.Hosting.Dart.Tests/`

For bug fixes:
- Add a test that reproduces the bug
- Verify the test fails before your fix
- Verify the test passes after your fix

### 4. Update Documentation

- Update README.md if you add new features
- Update XML documentation comments
- Add examples if appropriate
- Update CHANGELOG.md with your changes

## Submitting Changes

### 1. Commit Your Changes

```bash
git add .
git commit -m "Add: Brief description of your changes"
```

Use conventional commit messages:
- `Add:` for new features
- `Fix:` for bug fixes
- `Docs:` for documentation changes
- `Test:` for test changes
- `Refactor:` for code refactoring

### 2. Push to Your Fork

```bash
git push origin feature/your-feature-name
```

### 3. Create a Pull Request

1. Go to the GitHub repository
2. Click "New Pull Request"
3. Select your branch
4. Fill in the PR template:
   - Describe what you changed and why
   - Reference any related issues
   - Include screenshots if applicable
5. Submit the PR

### 4. Code Review

- Respond to feedback from maintainers
- Make requested changes
- Push updates to your branch (they'll automatically update the PR)

## What to Contribute

### Good First Issues

Look for issues labeled `good first issue` - these are great for getting started.

### Feature Ideas

Before implementing a large feature:
1. Open an issue to discuss it
2. Get feedback from maintainers
3. Agree on the approach
4. Then implement it

### Bug Reports

When reporting bugs, include:
- Steps to reproduce
- Expected behavior
- Actual behavior
- Your environment (OS, .NET version, Dart/Flutter versions)
- Any error messages or logs

### Bug Fixes

Bug fixes are always welcome! Please include a test that demonstrates the bug.

## Code of Conduct

### Be Respectful

- Be kind and courteous
- Respect different viewpoints
- Accept constructive criticism gracefully
- Focus on what's best for the project

### Be Professional

- Use welcoming and inclusive language
- Be patient with newcomers
- Help others learn and grow

## Questions?

If you have questions:
- Open an issue for discussion
- Tag it with `question` label

## License

By contributing, you agree that your contributions will be licensed under the MIT License.

## Thank You!

Your contributions make this project better for everyone. Thank you for taking the time to contribute!
