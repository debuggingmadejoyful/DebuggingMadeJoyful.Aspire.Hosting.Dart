# Publishing to NuGet

This guide walks through publishing the DebuggingMadeJoyful.Aspire.Hosting.Dart package to NuGet.org.

## Prerequisites

1. **NuGet Account**: Create an account at https://www.nuget.org if you don't have one
2. **API Key**: Generate an API key from https://www.nuget.org/account/apikeys
   - Recommended: Create a key with limited scope (push new packages and package versions)
   - Expiration: Set appropriate expiration date
   - Glob Pattern: `DebuggingMadeJoyful.Aspire.Hosting.Dart`

## Before Publishing

### 1. Update Repository URLs

Edit `src/DebuggingMadeJoyful.Aspire.Hosting.Dart/DebuggingMadeJoyful.Aspire.Hosting.Dart.csproj` and replace `YOUR_USERNAME` with your GitHub username:

```xml
<PackageProjectUrl>https://github.com/YOUR_USERNAME/DebuggingMadeJoyful.Aspire.Hosting.Dart</PackageProjectUrl>
<RepositoryUrl>https://github.com/YOUR_USERNAME/DebuggingMadeJoyful.Aspire.Hosting.Dart</RepositoryUrl>
```

### 2. Create GitHub Repository

```bash
# Create a new repository on GitHub named "DebuggingMadeJoyful.Aspire.Hosting.Dart"
# Then push your local repository:

git remote add origin https://github.com/YOUR_USERNAME/DebuggingMadeJoyful.Aspire.Hosting.Dart.git
git branch -M master
git push -u origin master
```

### 3. Run Tests

Ensure all tests pass before publishing:

```bash
dotnet test tests/DebuggingMadeJoyful.Aspire.Hosting.Dart.Tests/DebuggingMadeJoyful.Aspire.Hosting.Dart.Tests.csproj
```

### 4. Build Release Package

```bash
dotnet pack src/DebuggingMadeJoyful.Aspire.Hosting.Dart/DebuggingMadeJoyful.Aspire.Hosting.Dart.csproj -c Release -o packages
```

This creates `packages/DebuggingMadeJoyful.Aspire.Hosting.Dart.1.0.0.nupkg`

## Publishing to NuGet

### Option 1: Using dotnet CLI (Recommended)

```bash
dotnet nuget push packages/DebuggingMadeJoyful.Aspire.Hosting.Dart.1.0.0.nupkg --api-key YOUR_API_KEY --source https://api.nuget.org/v3/index.json
```

Replace `YOUR_API_KEY` with your actual API key from NuGet.org.

### Option 2: Using NuGet.org Web Interface

1. Go to https://www.nuget.org/packages/manage/upload
2. Click "Browse" and select `packages/DebuggingMadeJoyful.Aspire.Hosting.Dart.1.0.0.nupkg`
3. Click "Upload"
4. Review the package details
5. Click "Submit"

## After Publishing

### Package Validation

It takes a few minutes for NuGet to validate and index your package. You can check the status at:
https://www.nuget.org/packages/DebuggingMadeJoyful.Aspire.Hosting.Dart

### Update Your Projects

Once published, users can install the package:

```bash
dotnet add package DebuggingMadeJoyful.Aspire.Hosting.Dart
```

### Verify Installation

Test that the package works by installing it in a new Aspire project:

```bash
# Create a test Aspire app
mkdir test-aspire-app
cd test-aspire-app
dotnet new aspire
cd AppHost
dotnet add package DebuggingMadeJoyful.Aspire.Hosting.Dart
```

Then verify you can use it in `Program.cs`:

```csharp
var builder = DistributedApplication.CreateBuilder(args);

var flutter = builder.AddFlutterApp("frontend", "../flutter-app");

builder.Build().Run();
```

## Future Releases

### Versioning

Follow semantic versioning (SemVer):
- **Major** (x.0.0): Breaking changes
- **Minor** (1.x.0): New features, backwards compatible
- **Patch** (1.0.x): Bug fixes, backwards compatible

### Release Process

1. Update version in `src/DebuggingMadeJoyful.Aspire.Hosting.Dart/DebuggingMadeJoyful.Aspire.Hosting.Dart.csproj`
2. Update CHANGELOG.md (create one if it doesn't exist)
3. Commit and tag:
   ```bash
   git commit -am "Release v1.1.0"
   git tag v1.1.0
   git push origin master --tags
   ```
4. Build and publish:
   ```bash
   dotnet pack src/DebuggingMadeJoyful.Aspire.Hosting.Dart/DebuggingMadeJoyful.Aspire.Hosting.Dart.csproj -c Release -o packages
   dotnet nuget push packages/DebuggingMadeJoyful.Aspire.Hosting.Dart.1.1.0.nupkg --api-key YOUR_API_KEY --source https://api.nuget.org/v3/index.json
   ```

## Troubleshooting

### Package Already Exists

If you get an error that the package version already exists, you need to:
1. Increment the version number in the .csproj file
2. Rebuild the package
3. Try publishing again

Note: You cannot replace or delete a published version on NuGet.org

### Package Validation Failed

Common issues:
- Missing required metadata (license, description, etc.)
- Invalid README.md
- Missing dependencies

Check the validation errors on NuGet.org and fix them in your .csproj file.

### Unlisted Package

If you want to remove a package from search results but keep it downloadable:
1. Go to https://www.nuget.org/packages/DebuggingMadeJoyful.Aspire.Hosting.Dart
2. Click "Manage Package"
3. Click "Unlist"

## Security

**IMPORTANT**: Never commit your NuGet API key to the repository!

Store it securely:
- Use environment variables
- Use the dotnet user-secrets tool
- Use a password manager

```bash
# Store API key in environment variable (PowerShell)
$env:NUGET_API_KEY = "your-key-here"

# Then use it
dotnet nuget push packages/DebuggingMadeJoyful.Aspire.Hosting.Dart.1.0.0.nupkg --api-key $env:NUGET_API_KEY --source https://api.nuget.org/v3/index.json
```

## Links

- NuGet.org: https://www.nuget.org
- Package Management: https://www.nuget.org/account/Packages
- API Keys: https://www.nuget.org/account/apikeys
- NuGet Documentation: https://docs.microsoft.com/nuget/
