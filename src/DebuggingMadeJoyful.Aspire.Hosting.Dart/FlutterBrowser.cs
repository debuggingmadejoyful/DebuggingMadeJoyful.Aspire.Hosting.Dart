// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace DebuggingMadeJoyful.Aspire.Hosting.Dart;

/// <summary>
/// Specifies the browser to use for Flutter web application development.
/// </summary>
public enum FlutterBrowser
{
    /// <summary>
    /// Google Chrome browser (default for Flutter web development).
    /// </summary>
    Chrome,

    /// <summary>
    /// Microsoft Edge browser.
    /// </summary>
    Edge,

    /// <summary>
    /// Mozilla Firefox browser (experimental support in Flutter).
    /// </summary>
    Firefox
}
