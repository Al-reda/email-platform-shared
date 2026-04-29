namespace EmailPlatform.Shared.Contracts;

/// <summary>
/// Partial update for an announcement. All fields optional; nulls mean
/// "leave unchanged". Only accepted while the announcement is still Pending.
/// </summary>
public sealed record UpdateAnnouncementRequest
{
    public string? Subject { get; init; }
    public string? Body { get; init; }
    public IReadOnlyList<string>? Recipients { get; init; }
    public DateOnly? ScheduledFor { get; init; }
}
