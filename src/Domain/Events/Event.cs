using Domain.Categories;

namespace Domain.Events;

public class Event
{
    public EventId Id { get; private set; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public EventStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public EventDetails Details { get; private set; } = null!;

    public ICollection<EventCategory> Categories { get; private set; } = [];
    public ICollection<EventImage> Images { get; private set; } = [];
    public ICollection<EventStatusHistory> StatusHistory { get; private set; } = [];

    private Event()
    {
        Title = string.Empty;
        Description = string.Empty;
    }

    private Event(
        EventId id,
        string title,
        string description,
        EventStatus status,
        DateTime createdAt,
        DateTime? updatedAt,
        EventDetails details)
    {
        Id = id;
        Title = title;
        Description = description;
        Status = status;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
        Details = details;
    }

    public static Event New(
        EventId id,
        string title,
        string description,
        EventDetails details)
        => new(
            id,
            title.Trim(),
            description.Trim(),
            EventStatus.Draft,
            DateTime.UtcNow,
            null,
            details);

    public void Update(
        string title,
        string description,
        EventDetails details)
    {
        Title = title.Trim();
        Description = description.Trim();
        Details = details;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(EventDetails details)
    {
        Details = details;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(string? venue, string? city, EventDetails details, int? ageLimit = null)
    {
        Details = new EventDetails(
            venue ?? details.Venue,
            city ?? details.City,
            details.TicketPrice,
            ageLimit ?? details.AgeLimit);
        UpdatedAt = DateTime.UtcNow;
    }

    public bool CanTransitionTo(EventStatus newStatus)
    {
        if (Status == newStatus)
        {
            return false;
        }

        if (Status is EventStatus.Cancelled or EventStatus.Completed && newStatus == EventStatus.Draft)
        {
            return false;
        }

        return true;
    }

    public EventStatusHistory ChangeStatus(EventStatus newStatus, string? reason = null)
    {
        if (!CanTransitionTo(newStatus))
        {
            throw new InvalidOperationException(
                $"Cannot transition event status from '{Status}' to '{newStatus}'.");
        }

        var previousStatus = Status;
        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;

        var historyEntry = EventStatusHistory.New(
            EventStatusHistoryId.New(),
            Id,
            previousStatus,
            newStatus,
            reason);

        StatusHistory.Add(historyEntry);
        return historyEntry;
    }
}