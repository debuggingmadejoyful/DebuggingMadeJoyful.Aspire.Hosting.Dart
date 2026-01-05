// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace DebuggingMadeJoyful.Aspire.Hosting.Dart.Tests.Utils;

/// <summary>
/// Creates a temporary directory that is automatically cleaned up on dispose.
/// </summary>
public sealed class TestTempDirectory : IDisposable
{
    public string Path { get; }
    private bool _disposed;

    public TestTempDirectory()
    {
        Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "aspire-dart-tests", Guid.NewGuid().ToString());
        Directory.CreateDirectory(Path);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;

        try
        {
            if (Directory.Exists(Path))
            {
                Directory.Delete(Path, recursive: true);
            }
        }
        catch
        {
            // Ignore cleanup errors in tests
        }
    }
}
