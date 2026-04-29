using EmailPlatform.Shared.Contracts;

namespace EmailPlatform.Shared.Clients;

/// <summary>
/// HTTP client abstraction over the Storage Service's /internal/v1/announcements API.
/// Used by Compose, Read, Email Worker, and Scheduler — anyone who needs to touch
/// announcement data but must NOT talk to DynamoDB directly.
/// </summary>
public interface IStorageClient
{
    Task<Announcement> CreateAsync(CreateAnnouncementRequest request, CancellationToken ct);

    Task<Announcement?> GetAsync(string announcementId, CancellationToken ct);

    Task<AnnouncementListResponse> ListByManagerAsync(
        string managerId, int limit, string? nextToken, CancellationToken ct);

    Task<AnnouncementListResponse> QueryByStatusAsync(
        AnnouncementStatus status, DateOnly scheduledOnOrBefore, CancellationToken ct);

    Task<Announcement?> UpdateAsync(
        string announcementId, UpdateAnnouncementRequest update, CancellationToken ct);

    Task<Announcement?> UpdateStatusAsync(
        string announcementId, AnnouncementStatus newStatus, string? errorMessage, CancellationToken ct);
}

/// <summary>
/// Thrown when Storage returns a specific business error (e.g. 409 edit-after-queued).
/// Carries the HTTP status so the caller can translate to its own response.
/// </summary>
public sealed class StorageClientException : Exception
{
    public int StatusCode { get; }
    public string? ResponseBody { get; }

    public StorageClientException(int statusCode, string? responseBody, string message)
        : base(message)
    {
        StatusCode = statusCode;
        ResponseBody = responseBody;
    }
}
