namespace EmailPlatform.Shared.Clients;

/// <summary>
/// Config for the HttpClient that talks to the Storage Service.
///
/// Factor 3 (Config): set via STORAGECLIENT__BASEURL environment variable.
/// Factor 4 (Backing services): Storage is attached over HTTP — swap the URL
/// and we move from local dev to Fargate without touching code.
/// </summary>
public sealed class StorageClientOptions
{
    public const string SectionName = "StorageClient";

    /// <summary>Base URL of the Storage Service, e.g. http://localhost:5001 or http://storage.internal:80</summary>
    public string BaseUrl { get; set; } = "http://localhost:5001";
}
