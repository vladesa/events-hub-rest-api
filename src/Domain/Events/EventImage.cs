namespace Domain.Events;

public class EventImage
{
    public EventImageId Id { get; private set; }
    public string OriginalName { get; private set; }
    public EventId EventId { get; private set; }
    public Event? Event { get; private set; }

    private EventImage(EventImageId id, string originalName, EventId eventId)
    {
        Id = id;
        OriginalName = originalName;
        EventId = eventId;
    }

    public static EventImage New(EventImageId id, string originalName, EventId eventId)
        => new(id, originalName, eventId);

    public string GetStoragePath()
        => $"{EventId}/{Id}{Path.GetExtension(OriginalName)}";
}