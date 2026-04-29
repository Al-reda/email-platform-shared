# Email Platform — Shared

Shared DTOs, enums, and `IStorageClient` used by all Email Platform microservices.

## Published as NuGet package

This project is published to GitHub Packages as `EmailPlatform.Shared`.

Other services install it with:
```bash
dotnet add package EmailPlatform.Shared --version 1.0.0 --source github-al-reda
```

## Contents

- `Announcement.cs` — the main data record
- `AnnouncementStatus.cs` — enum: Pending → Queued → Sent / Failed
- `Contracts/` — request/response shapes (Create, Update, UpdateStatus, ListResponse, EmailJobMessage)
- `Clients/` — `IStorageClient` + `StorageClient` (typed HTTP client for calling Storage Service)
