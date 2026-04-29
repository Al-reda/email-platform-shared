namespace EmailPlatform.Shared.Contracts;

/// <summary>
/// Status transition request. Used by:
/// - Scheduler Lambda:  Pending → Queued
/// - Email Worker:      Queued  → Sent     (on success)
/// - Email Worker:      Queued  → Failed   (on unrecoverable SES error; with ErrorMessage)
/// </summary>
public sealed record UpdateStatusRequest
{
    public required AnnouncementStatus Status { get; init; }
    public string? ErrorMessage { get; init; }
}
