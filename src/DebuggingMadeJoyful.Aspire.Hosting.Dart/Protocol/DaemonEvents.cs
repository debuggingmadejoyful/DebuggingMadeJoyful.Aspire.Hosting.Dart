// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Text.Json.Serialization;

namespace DebuggingMadeJoyful.Aspire.Hosting.Dart.Protocol;

/// <summary>
/// Event data for the "app.start" event, emitted when a Flutter app begins starting.
/// </summary>
public class AppStartEvent
{
    /// <summary>
    /// The unique identifier for this app instance.
    /// </summary>
    [JsonPropertyName("appId")]
    public required string AppId { get; init; }

    /// <summary>
    /// The device ID the app is running on.
    /// </summary>
    [JsonPropertyName("deviceId")]
    public string? DeviceId { get; init; }

    /// <summary>
    /// The directory containing the Flutter project.
    /// </summary>
    [JsonPropertyName("directory")]
    public string? Directory { get; init; }

    /// <summary>
    /// Whether this app supports hot restart.
    /// </summary>
    [JsonPropertyName("supportsRestart")]
    public bool SupportsRestart { get; init; }

    /// <summary>
    /// The run mode (debug, profile, release).
    /// </summary>
    [JsonPropertyName("mode")]
    public string? Mode { get; init; }
}

/// <summary>
/// Event data for the "app.debugPort" event, emitted when the VM service is available.
/// </summary>
public class AppDebugPortEvent
{
    /// <summary>
    /// The app ID.
    /// </summary>
    [JsonPropertyName("appId")]
    public required string AppId { get; init; }

    /// <summary>
    /// The port number of the VM service.
    /// </summary>
    [JsonPropertyName("port")]
    public int Port { get; init; }

    /// <summary>
    /// The WebSocket URI for the VM service.
    /// </summary>
    [JsonPropertyName("wsUri")]
    public string? WsUri { get; init; }
}

/// <summary>
/// Event data for the "app.started" event, emitted when the app is fully started and ready.
/// </summary>
public class AppStartedEvent
{
    /// <summary>
    /// The app ID.
    /// </summary>
    [JsonPropertyName("appId")]
    public required string AppId { get; init; }
}

/// <summary>
/// Event data for "app.log" and "daemon.log" events.
/// </summary>
public class AppLogEvent
{
    /// <summary>
    /// The app ID (null for daemon.log events).
    /// </summary>
    [JsonPropertyName("appId")]
    public string? AppId { get; init; }

    /// <summary>
    /// The log message.
    /// </summary>
    [JsonPropertyName("log")]
    public string? Log { get; init; }

    /// <summary>
    /// Whether this is an error log.
    /// </summary>
    [JsonPropertyName("error")]
    public bool Error { get; init; }
}

/// <summary>
/// Event data for "app.progress" events, showing operation progress.
/// </summary>
public class AppProgressEvent
{
    /// <summary>
    /// The app ID.
    /// </summary>
    [JsonPropertyName("appId")]
    public required string AppId { get; init; }

    /// <summary>
    /// The progress operation ID.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The progress message.
    /// </summary>
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    /// <summary>
    /// The type of progress (e.g., "hot.reload", "hot.restart").
    /// </summary>
    [JsonPropertyName("progressId")]
    public string? ProgressId { get; init; }

    /// <summary>
    /// Whether this progress operation is finished.
    /// </summary>
    [JsonPropertyName("finished")]
    public bool Finished { get; init; }
}

/// <summary>
/// Event data for "app.stop" events, emitted when an app stops.
/// </summary>
public class AppStopEvent
{
    /// <summary>
    /// The app ID.
    /// </summary>
    [JsonPropertyName("appId")]
    public required string AppId { get; init; }

    /// <summary>
    /// The error message if the app stopped due to an error.
    /// </summary>
    [JsonPropertyName("error")]
    public string? Error { get; init; }

    /// <summary>
    /// The stack trace if the app stopped due to an error.
    /// </summary>
    [JsonPropertyName("trace")]
    public string? Trace { get; init; }
}

/// <summary>
/// Event data for "daemon.showMessage" events.
/// </summary>
public class DaemonShowMessageEvent
{
    /// <summary>
    /// The log level (info, warning, error).
    /// </summary>
    [JsonPropertyName("level")]
    public string? Level { get; init; }

    /// <summary>
    /// The title of the message.
    /// </summary>
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// The message body.
    /// </summary>
    [JsonPropertyName("message")]
    public string? Message { get; init; }
}

/// <summary>
/// Event data for "app.webLaunchUrl" events, for web apps.
/// </summary>
public class AppWebLaunchUrlEvent
{
    /// <summary>
    /// The app ID.
    /// </summary>
    [JsonPropertyName("appId")]
    public required string AppId { get; init; }

    /// <summary>
    /// The URL where the web app can be accessed.
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get; init; }

    /// <summary>
    /// Whether the URL was already launched in a browser.
    /// </summary>
    [JsonPropertyName("launched")]
    public bool Launched { get; init; }
}
