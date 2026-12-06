# GitHub Actions Setup Guide

This repository includes two GitHub Actions workflows for automated building, testing, and publishing.

## Workflows

### 1. CI Workflow (`.github/workflows/ci.yml`)

**Triggers:**
- Push to `master` branch
- Pull requests to `master` branch
- Manual trigger via workflow_dispatch

**What it does:**
- Restores dependencies
- Builds the project in Release configuration
- Runs all tests
- Creates NuGet package
- Uploads package as artifact

**Status:** Runs automatically on every push/PR

### 2. Publish Workflow (`.github/workflows/publish.yml`)

**Triggers:**
- When a new GitHub release is published
- Manual trigger via workflow_dispatch

**What it does:**
- Restores dependencies
- Builds the project in Release configuration
- Runs all tests (publishes only if tests pass)
- Creates NuGet package
- Publishes to NuGet.org
- Uploads package as artifact

**Status:** Requires NuGet API key secret

## Setup Instructions

### Step 1: Get Your NuGet API Key

1. Go to https://www.nuget.org/account/apikeys
2. Click "Create"
3. Fill in the form:
   - **Key Name**: `GitHub Actions - DebuggingMadeJoyful.Aspire.Hosting.Dart`
   - **Expiration**: Choose an appropriate date (1 year recommended)
   - **Scopes**: Select "Push" and "Push new packages and package versions"
   - **Glob Pattern**: `DebuggingMadeJoyful.Aspire.Hosting.Dart`
4. Click "Create"
5. **IMPORTANT**: Copy the API key immediately (you won't be able to see it again!)

### Step 2: Add API Key to GitHub Secrets

1. Go to your GitHub repository: https://github.com/debuggingmadejoyful/DebuggingMadeJoyful.Aspire.Hosting.Dart
2. Click "Settings" tab
3. In the left sidebar, expand "Secrets and variables" → click "Actions"
4. Click "New repository secret"
5. Fill in:
   - **Name**: `NUGET_API_KEY`
   - **Secret**: Paste your NuGet API key
6. Click "Add secret"

### Step 3: Push Workflows to GitHub

```bash
cd C:\repos\DebuggingMadeJoyful.Aspire.Hosting.Dart
git add .github/
git commit -m "Add GitHub Actions workflows for CI and publishing"
git push origin master
```

### Step 4: Verify CI Workflow

1. Go to https://github.com/debuggingmadejoyful/DebuggingMadeJoyful.Aspire.Hosting.Dart/actions
2. You should see the CI workflow running
3. Wait for it to complete (should take ~2-3 minutes)
4. Verify all steps pass with green checkmarks

## Publishing a Release

### Option 1: Create a GitHub Release (Recommended)

1. Go to https://github.com/debuggingmadejoyful/DebuggingMadeJoyful.Aspire.Hosting.Dart/releases
2. Click "Draft a new release"
3. Fill in:
   - **Tag**: `v1.0.0` (must match version in .csproj)
   - **Release title**: `v1.0.0`
   - **Description**: Copy from CHANGELOG.md or write release notes
4. Check "Set as the latest release"
5. Click "Publish release"

The publish workflow will automatically:
- Build and test the package
- Publish to NuGet.org
- Take ~5-10 minutes for NuGet to index

### Option 2: Manual Workflow Trigger

1. Go to https://github.com/debuggingmadejoyful/DebuggingMadeJoyful.Aspire.Hosting.Dart/actions
2. Click on "Publish to NuGet" workflow
3. Click "Run workflow" button
4. Select branch (usually `main`)
5. Click "Run workflow"

**Note**: This is useful for testing or republishing, but creating a GitHub release is the standard approach.

## Versioning

Before creating a release, update the version number:

1. Edit `src/DebuggingMadeJoyful.Aspire.Hosting.Dart/DebuggingMadeJoyful.Aspire.Hosting.Dart.csproj`:
   ```xml
   <Version>1.0.1</Version>  <!-- Update this -->
   ```

2. Update `CHANGELOG.md` with changes

3. Commit and push:
   ```bash
   git add src/DebuggingMadeJoyful.Aspire.Hosting.Dart/DebuggingMadeJoyful.Aspire.Hosting.Dart.csproj CHANGELOG.md
   git commit -m "Bump version to 1.0.1"
   git push origin master
   ```

4. Create GitHub release with tag `v1.0.1`

## Workflow Status Badges

Add these to your README.md to show workflow status:

```markdown
[![CI](https://github.com/debuggingmadejoyful/DebuggingMadeJoyful.Aspire.Hosting.Dart/actions/workflows/ci.yml/badge.svg)](https://github.com/debuggingmadejoyful/DebuggingMadeJoyful.Aspire.Hosting.Dart/actions/workflows/ci.yml)
[![Publish to NuGet](https://github.com/debuggingmadejoyful/DebuggingMadeJoyful.Aspire.Hosting.Dart/actions/workflows/publish.yml/badge.svg)](https://github.com/debuggingmadejoyful/DebuggingMadeJoyful.Aspire.Hosting.Dart/actions/workflows/publish.yml)
[![NuGet](https://img.shields.io/nuget/v/DebuggingMadeJoyful.Aspire.Hosting.Dart.svg)](https://www.nuget.org/packages/DebuggingMadeJoyful.Aspire.Hosting.Dart)
```

## Troubleshooting

### CI Workflow Fails

**Build errors:**
- Check the build logs in the Actions tab
- Fix errors locally first, then push

**Test failures:**
- Run tests locally: `dotnet test tests/DebuggingMadeJoyful.Aspire.Hosting.Dart.Tests/DebuggingMadeJoyful.Aspire.Hosting.Dart.Tests.csproj`
- Fix failing tests before pushing

### Publish Workflow Fails

**"Package already exists" error:**
- You're trying to publish a version that already exists on NuGet
- Increment the version number in .csproj
- Create a new release with the new version tag

**"401 Unauthorized" error:**
- Check that `NUGET_API_KEY` secret is set correctly
- Verify the API key hasn't expired
- Ensure the API key has "Push" permissions

**"The API key is invalid" error:**
- The API key may have been revoked
- Create a new API key on NuGet.org
- Update the GitHub secret

### Workflow Doesn't Trigger

**For CI workflow:**
- Ensure you pushed to the `main` branch
- Check the workflow file syntax (no YAML errors)

**For publish workflow:**
- Ensure you created a GitHub Release (not just a tag)
- The release must be "published" (not a draft)

## Security Best Practices

1. **API Key Scope**: Use the most restrictive scope possible (push only)
2. **Expiration**: Set an expiration date on your API key
3. **Glob Pattern**: Restrict to only your package name
4. **Key Rotation**: Rotate your API key periodically
5. **Secret Access**: Only repository collaborators with appropriate permissions can see/edit secrets

## Manual Publishing (Alternative)

If you prefer not to use GitHub Actions, you can still publish manually:

```bash
# Build and pack locally
dotnet pack src/DebuggingMadeJoyful.Aspire.Hosting.Dart/DebuggingMadeJoyful.Aspire.Hosting.Dart.csproj -c Release -o packages

# Publish to NuGet
dotnet nuget push packages/DebuggingMadeJoyful.Aspire.Hosting.Dart.1.0.0.nupkg --api-key YOUR_API_KEY --source https://api.nuget.org/v3/index.json
```

## Links

- Repository Actions: https://github.com/debuggingmadejoyful/DebuggingMadeJoyful.Aspire.Hosting.Dart/actions
- NuGet Package: https://www.nuget.org/packages/DebuggingMadeJoyful.Aspire.Hosting.Dart
- NuGet API Keys: https://www.nuget.org/account/apikeys
- GitHub Actions Documentation: https://docs.github.com/actions
