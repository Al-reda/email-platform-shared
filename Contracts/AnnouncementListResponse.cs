namespace EmailPlatform.Shared.Contracts;

/// <summary>
/// Paginated list response. NextToken is opaque from the client's perspective
/// — they pass it back unchanged to get the next page. Internally it's the
/// base64-encoded DynamoDB LastEvaluatedKey.
/// </summary>
public sealed record AnnouncementListResponse
{
    public required IReadOnlyList<Announcement> Items { get; init; }
    public string? NextToken { get; init; }
}
