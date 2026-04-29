namespace EmailPlatform.Shared.Contracts;

/// <summary>
/// Request body for creating a new announcement.
///
/// Used by:
/// - Storage Service internal endpoint (ManagerId set by caller, Compose or tests)
/// - Compose Service translates its own public request into this by stamping
///   ManagerId from the X-Manager-Id header.
/// </summary>
public sealed record CreateAnnouncementRequest
{
    public required string ManagerId { get; init; }
    public required string Subject { get; init; }
    public required string Body { get; init; }
    public required IReadOnlyList<string> Recipients { get; init; }
    public required DateOnly ScheduledFor { get; init; }
}
