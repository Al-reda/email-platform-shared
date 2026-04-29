namespace EmailPlatform.Shared;

/// <summary>
/// Lifecycle states of an announcement.
///
/// Flow:  Pending → Queued → Sent
///           │         │
///           └── (edit)─┘    (edits allowed only while Pending)
///
/// Failed is a terminal sink from any state where SES rejects the send.
///
/// The transition Pending → Queued happens in the Scheduler before the SQS
/// message is sent. This prevents double-sending if the Scheduler runs twice
/// (EventBridge guarantees at-least-once, not exactly-once).
/// </summary>
public enum AnnouncementStatus
{
    Pending = 0,
    Queued  = 1,
    Sent    = 2,
    Failed  = 3
}
