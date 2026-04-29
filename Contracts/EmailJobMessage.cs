namespace EmailPlatform.Shared.Contracts;

/// <summary>
/// Shape of the SQS message the Scheduler sends and the Email Worker consumes.
/// Intentionally tiny — we carry only the ID, not the full announcement, so
/// the Email Worker always fetches the latest version from Storage (no stale
/// copies of body/recipients if an admin edits something in-flight).
///
/// Attempt is populated by the worker for logging/observability; SQS itself
/// tracks receive counts separately.
/// </summary>
public sealed record EmailJobMessage
{
    public required string AnnouncementId { get; init; }
    public int Attempt { get; init; } = 1;
}
