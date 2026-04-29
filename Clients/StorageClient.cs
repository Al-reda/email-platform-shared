using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using EmailPlatform.Shared.Contracts;

namespace EmailPlatform.Shared.Clients;

/// <summary>
/// Concrete HTTP implementation of IStorageClient. Uses a typed HttpClient
/// so the base address, timeouts, and retry policies are configured once in
/// Program.cs and injected here.
/// </summary>
public sealed class StorageClient : IStorageClient
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    private readonly HttpClient _http;

    public StorageClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<Announcement> CreateAsync(CreateAnnouncementRequest request, CancellationToken ct)
    {
        using var response = await _http.PostAsJsonAsync("/internal/v1/announcements", request, JsonOpts, ct);
        await EnsureOkAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<Announcement>(JsonOpts, ct))!;
    }

    public async Task<Announcement?> GetAsync(string announcementId, CancellationToken ct)
    {
        using var response = await _http.GetAsync($"/internal/v1/announcements/{announcementId}", ct);
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        await EnsureOkAsync(response, ct);
        return await response.Content.ReadFromJsonAsync<Announcement>(JsonOpts, ct);
    }

    public async Task<AnnouncementListResponse> ListByManagerAsync(
        string managerId, int limit, string? nextToken, CancellationToken ct)
    {
        var qs = $"?managerId={Uri.EscapeDataString(managerId)}&limit={limit}";
        if (!string.IsNullOrEmpty(nextToken))
        {
            qs += $"&nextToken={Uri.EscapeDataString(nextToken)}";
        }
        using var response = await _http.GetAsync($"/internal/v1/announcements{qs}", ct);
        await EnsureOkAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<AnnouncementListResponse>(JsonOpts, ct))!;
    }

    public async Task<AnnouncementListResponse> QueryByStatusAsync(
        AnnouncementStatus status, DateOnly scheduledOnOrBefore, CancellationToken ct)
    {
        var qs = $"?status={status.ToString().ToUpperInvariant()}" +
                 $"&scheduledBefore={scheduledOnOrBefore.ToString("O", CultureInfo.InvariantCulture)}";
        using var response = await _http.GetAsync($"/internal/v1/announcements{qs}", ct);
        await EnsureOkAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<AnnouncementListResponse>(JsonOpts, ct))!;
    }

    public async Task<Announcement?> UpdateAsync(
        string announcementId, UpdateAnnouncementRequest update, CancellationToken ct)
    {
        using var response = await _http.PutAsJsonAsync(
            $"/internal/v1/announcements/{announcementId}", update, JsonOpts, ct);
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        await EnsureOkAsync(response, ct);
        return await response.Content.ReadFromJsonAsync<Announcement>(JsonOpts, ct);
    }

    public async Task<Announcement?> UpdateStatusAsync(
        string announcementId, AnnouncementStatus newStatus, string? errorMessage, CancellationToken ct)
    {
        var body = new UpdateStatusRequest { Status = newStatus, ErrorMessage = errorMessage };
        using var response = await _http.PatchAsJsonAsync(
            $"/internal/v1/announcements/{announcementId}/status", body, JsonOpts, ct);
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        await EnsureOkAsync(response, ct);
        return await response.Content.ReadFromJsonAsync<Announcement>(JsonOpts, ct);
    }

    private static async Task EnsureOkAsync(HttpResponseMessage response, CancellationToken ct)
    {
        if (response.IsSuccessStatusCode) return;
        var body = await response.Content.ReadAsStringAsync(ct);
        throw new StorageClientException(
            (int)response.StatusCode, body,
            $"Storage returned {(int)response.StatusCode}: {body}");
    }
}
