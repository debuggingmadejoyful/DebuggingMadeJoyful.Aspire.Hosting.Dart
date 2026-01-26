// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Text.Json.Serialization;

namespace DebuggingMadeJoyful.Aspire.Hosting.Dart.Protocol;

/// <summary>
/// Base class for Flutter daemon JSON-RPC messages.
/// </summary>
public abstract class DaemonMessage
{
}

/// <summary>
/// Represents a JSON-RPC request to the Flutter daemon.
/// </summary>
/// <remarks>
/// Requests are sent as JSON arrays: [{"method":"app.restart","params":{...},"id":1}]
/// </remarks>
public class DaemonRequest : DaemonMessage
{
    /// <summary>
    /// The method name to invoke (e.g., "app.restart", "app.stop").
    /// </summary>
    [JsonPropertyName("method")]
    public required string Method { get; init; }

    /// <summary>
    /// The parameters for the method call.
    /// </summary>
    [JsonPropertyName("params")]
    public object? Params { get; init; }

    /// <summary>
    /// The unique request ID for correlating responses.
    /// </summary>
    [JsonPropertyName("id")]
    public int Id { get; init; }
}

/// <summary>
/// Represents a JSON-RPC response from the Flutter daemon.
/// </summary>
public class DaemonResponse : DaemonMessage
{
    /// <summary>
    /// The request ID this response correlates to.
    /// </summary>
    [JsonPropertyName("id")]
    public int Id { get; init; }

    /// <summary>
    /// The result of a successful request.
    /// </summary>
    [JsonPropertyName("result")]
    public object? Result { get; init; }

    /// <summary>
    /// Error information if the request failed.
    /// </summary>
    [JsonPropertyName("error")]
    public DaemonError? Error { get; init; }

    /// <summary>
    /// Indicates whether this response represents an error.
    /// </summary>
    [JsonIgnore]
    public bool IsError => Error != null;
}

/// <summary>
/// Represents an error in a daemon response.
/// </summary>
public class DaemonError
{
    /// <summary>
    /// The error code.
    /// </summary>
    [JsonPropertyName("code")]
    public int Code { get; init; }

    /// <summary>
    /// The error message.
    /// </summary>
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    /// <summary>
    /// Additional error data.
    /// </summary>
    [JsonPropertyName("data")]
    public object? Data { get; init; }
}

/// <summary>
/// Represents a JSON-RPC event from the Flutter daemon.
/// </summary>
public class DaemonEvent : DaemonMessage
{
    /// <summary>
    /// The event name (e.g., "app.start", "app.log").
    /// </summary>
    [JsonPropertyName("event")]
    public required string Event { get; init; }

    /// <summary>
    /// The event parameters.
    /// </summary>
    [JsonPropertyName("params")]
    public Dictionary<string, object?>? Params { get; init; }
}

/// <summary>
/// Parameters for the app.restart command.
/// </summary>
public class AppRestartParams
{
    /// <summary>
    /// The app ID to restart.
    /// </summary>
    [JsonPropertyName("appId")]
    public required string AppId { get; init; }

    /// <summary>
    /// If true, performs a full restart. If false, performs a hot reload.
    /// </summary>
    [JsonPropertyName("fullRestart")]
    public bool FullRestart { get; init; }

    /// <summary>
    /// Reason for the restart (for analytics).
    /// </summary>
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>
    /// Whether to pause after restart (for debugging).
    /// </summary>
    [JsonPropertyName("pause")]
    public bool Pause { get; init; }
}

/// <summary>
/// Parameters for app.stop and app.detach commands.
/// </summary>
public class AppStopParams
{
    /// <summary>
    /// The app ID to stop or detach.
    /// </summary>
    [JsonPropertyName("appId")]
    public required string AppId { get; init; }
}

/// <summary>
/// Parameters for app.callServiceExtension command.
/// </summary>
public class AppCallServiceExtensionParams
{
    /// <summary>
    /// The app ID.
    /// </summary>
    [JsonPropertyName("appId")]
    public required string AppId { get; init; }

    /// <summary>
    /// The service extension method name.
    /// </summary>
    [JsonPropertyName("methodName")]
    public required string MethodName { get; init; }

    /// <summary>
    /// Optional parameters for the service extension.
    /// </summary>
    [JsonPropertyName("params")]
    public Dictionary<string, object?>? Params { get; init; }
}

/// <summary>
/// Result from an app.restart command.
/// </summary>
public class AppRestartResult
{
    /// <summary>
    /// The result code (0 = success).
    /// </summary>
    [JsonPropertyName("code")]
    public int Code { get; init; }

    /// <summary>
    /// Human-readable message about the restart.
    /// </summary>
    [JsonPropertyName("message")]
    public string? Message { get; init; }
}
