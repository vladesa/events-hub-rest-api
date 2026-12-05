namespace Domain.Events;

public class Event
{
    public EventId Id { get; private set; } = null!;
    public string Title { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public EventDetails Details { get; private set; } = null!;

    public ICollection<EventCategory> Categories { get; private set; } = [];
    public ICollection<EventImage> Images { get; private set; } = [];

    
    private Event() { }

    private Event(
        EventId id,
        string title,
        string description,
        DateTime createdAt,
        EventDetails details)
    {
        Id = id;
        Title = title;
        Description = description;
        CreatedAt = createdAt;
        Details = details;
    }

    public static Event New(
        EventId id,
        string title,
        string description,
        EventDetails? details = null)
        => new(id, title, description, DateTime.UtcNow, details ?? EventDetails.Empty());

    public void UpdateDetails(string title, string description, EventDetails? details)
    {
        Title = title;
        Description = description;
        Details = details ?? EventDetails.Empty();
        UpdatedAt = DateTime.UtcNow;
    }
}