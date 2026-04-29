namespace EmailPlatform.Shared;

/// <summary>
/// The canonical announcement record. Every service speaks this shape.
/// A plain record with init-only properties — immutable once created, which
/// is what we want for a value that travels across service boundaries.
/// </summary>
public sealed record Announcement
{
    /// <summary>Globally unique ID. We use a GUID formatted without dashes.</summary>
    public required string AnnouncementId { get; init; }

    /// <summary>Identifier of the manager who composed this announcement.</summary>
    public required string ManagerId { get; init; }

    public required string Subject { get; init; }

    public required string Body { get; init; }

    /// <summary>Email addresses of employees who should receive this announcement.</summary>
    public required IReadOnlyList<string> Recipients { get; init; }

    /// <summary>Calendar date the announcement is scheduled to go out (UTC).</summary>
    public required DateOnly ScheduledFor { get; init; }

    public AnnouncementStatus Status { get; init; } = AnnouncementStatus.Pending;

    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>Populated when the Email Worker has dispatched the email.</summary>
    public DateTimeOffset? SentAt { get; init; }

    /// <summary>Populated when Status transitions to Failed.</summary>
    public string? ErrorMessage { get; init; }
}
