# Quick Start: Publishing DebuggingMadeJoyful.Aspire.Hosting.Dart

This guide gets you from local repository to published NuGet package in just a few steps.

## Prerequisites Checklist

- [ ] NuGet.org account created
- [ ] GitHub repository created (debuggingmadejoyful/DebuggingMadeJoyful.Aspire.Hosting.Dart)
- [ ] Local git repository is ready at C:\repos\DebuggingMadeJoyful.Aspire.Hosting.Dart

## Step-by-Step Publishing Guide

### 1. Push to GitHub (First Time)

```bash
cd C:\repos\DebuggingMadeJoyful.Aspire.Hosting.Dart
git remote add origin https://github.com/debuggingmadejoyful/DebuggingMadeJoyful.Aspire.Hosting.Dart.git
git branch -M master
git push -u origin master
```

**What this does:**
- Creates the repository on GitHub
- Pushes all code, tests, and documentation
- Triggers the CI workflow automatically

**Verify:**
- Go to https://github.com/debuggingmadejoyful/DebuggingMadeJoyful.Aspire.Hosting.Dart
- You should see all files
- Go to Actions tab - CI workflow should be running

### 2. Get NuGet API Key

1. Go to https://www.nuget.org/account/apikeys
2. Click "Create"
3. Settings:
   - Name: `GitHub Actions - DebuggingMadeJoyful.Aspire.Hosting.Dart`
   - Expiration: 365 days
   - Scopes: ✅ Push, ✅ Push new packages
   - Glob Pattern: `DebuggingMadeJoyful.Aspire.Hosting.Dart`
4. Click "Create"
5. **COPY THE KEY IMMEDIATELY** (you can't see it again!)

### 3. Add Secret to GitHub

1. Go to https://github.com/debuggingmadejoyful/DebuggingMadeJoyful.Aspire.Hosting.Dart/settings/secrets/actions
2. Click "New repository secret"
3. Name: `NUGET_API_KEY`
4. Secret: Paste your NuGet API key
5. Click "Add secret"

### 4. Create GitHub Release (Publishes to NuGet!)

1. Go to https://github.com/debuggingmadejoyful/DebuggingMadeJoyful.Aspire.Hosting.Dart/releases/new
2. Fill in:
   - **Tag**: `v1.0.0` (create new tag)
   - **Release title**: `v1.0.0 - Initial Release`
   - **Description**:
     ```markdown
     First stable release of DebuggingMadeJoyful.Aspire.Hosting.Dart!
     
     ## Features
     - Dart CLI application support
     - Flutter web application support
     - Flutter desktop application support
     - Compile-time configuration via --dart-define
     - OpenTelemetry integration
     - Browser configuration
     - Interactive commands
     - 74 comprehensive tests
     
     Install with:
     ```bash
     dotnet add package DebuggingMadeJoyful.Aspire.Hosting.Dart
     ```
     
     See README for full documentation.
     ```
3. Check "Set as the latest release"
4. Click "Publish release"

**What happens next:**
- GitHub Actions workflow triggers automatically
- Builds and tests the package
- Publishes to NuGet.org (takes ~2-3 minutes)
- NuGet indexes the package (~5-10 minutes)

### 5. Verify Publication

**Check GitHub Actions:**
1. Go to https://github.com/debuggingmadejoyful/DebuggingMadeJoyful.Aspire.Hosting.Dart/actions
2. You should see "Publish to NuGet" workflow running
3. Wait for green checkmark (takes ~2-3 minutes)

**Check NuGet.org:**
1. Wait 5-10 minutes after workflow completes
2. Go to https://www.nuget.org/packages/DebuggingMadeJoyful.Aspire.Hosting.Dart
3. You should see version 1.0.0 listed

**Test Installation:**
```bash
# Create a test project
mkdir test-project
cd test-project
dotnet new aspire
cd AppHost
dotnet add package DebuggingMadeJoyful.Aspire.Hosting.Dart
```

If it installs successfully, you're done! 🎉

## Future Releases

For version 1.0.1, 1.1.0, etc.:

1. **Update version:**
   ```bash
   cd C:\repos\DebuggingMadeJoyful.Aspire.Hosting.Dart
   # Edit src/DebuggingMadeJoyful.Aspire.Hosting.Dart/DebuggingMadeJoyful.Aspire.Hosting.Dart.csproj
   # Change <Version>1.0.0</Version> to <Version>1.0.1</Version>
   ```

2. **Update CHANGELOG.md:**
   ```markdown
   ## [1.0.1] - 2026-01-XX
   
   ### Fixed
   - Bug fix description
   ```

3. **Commit and push:**
   ```bash
   git add .
   git commit -m "Release v1.0.1"
   git push origin master
   ```

4. **Create new release:**
   - Go to https://github.com/debuggingmadejoyful/DebuggingMadeJoyful.Aspire.Hosting.Dart/releases/new
   - Tag: `v1.0.1`
   - Title: `v1.0.1`
   - Description: Copy from CHANGELOG.md
   - Publish

Done! GitHub Actions handles everything else.

## Troubleshooting

### "Package already exists"
- You tried to publish the same version twice
- Solution: Increment version number in .csproj

### "401 Unauthorized"
- NuGet API key is wrong or expired
- Solution: Check the secret in GitHub settings

### CI/Publish workflow doesn't run
- Make sure you "published" the release (not saved as draft)
- Check Actions tab for error messages

### Package doesn't appear on NuGet
- Wait 10-15 minutes (indexing can be slow)
- Check the workflow completed successfully
- Check for errors at https://www.nuget.org/account/Packages

## Important Files

- **Package**: `packages/DebuggingMadeJoyful.Aspire.Hosting.Dart.1.0.0.nupkg`
- **CI Workflow**: `.github/workflows/ci.yml`
- **Publish Workflow**: `.github/workflows/publish.yml`
- **Full Guide**: `.github/ACTIONS.md`

## Support

- Issues: https://github.com/debuggingmadejoyful/DebuggingMadeJoyful.Aspire.Hosting.Dart/issues
- Discussions: https://github.com/debuggingmadejoyful/DebuggingMadeJoyful.Aspire.Hosting.Dart/discussions
- NuGet: https://www.nuget.org/packages/DebuggingMadeJoyful.Aspire.Hosting.Dart

---

**Note**: After the first release, all future releases are fully automated! Just create a GitHub release and GitHub Actions does the rest.
