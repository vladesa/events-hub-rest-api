namespace Domain.Events;

public readonly record struct EventStatusHistoryId(Guid Value)
{
    public static EventStatusHistoryId New() => new(Guid.NewGuid());
    public static EventStatusHistoryId Empty => new(Guid.Empty);
}

public class EventStatusHistory
{
    public EventStatusHistoryId Id { get; private set; }
    public EventId EventId { get; private set; }
    public EventStatus OldStatus { get; private set; }
    public EventStatus NewStatus { get; private set; }
    public string? Reason { get; private set; }
    public DateTime ChangedAt { get; private set; }

    public Event? Event { get; private set; }

    private EventStatusHistory(
        EventStatusHistoryId id,
        EventId eventId,
        EventStatus oldStatus,
        EventStatus newStatus,
        string? reason,
        DateTime changedAt)
    {
        Id = id;
        EventId = eventId;
        OldStatus = oldStatus;
        NewStatus = newStatus;
        Reason = reason;
        ChangedAt = changedAt;
    }

    public static EventStatusHistory New(
        EventStatusHistoryId id,
        EventId eventId,
        EventStatus oldStatus,
        EventStatus newStatus,
        string? reason = null)
        => new(id, eventId, oldStatus, newStatus, reason?.Trim(), DateTime.UtcNow);
}