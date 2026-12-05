using Domain.Categories;

namespace Domain.Events;

public class EventCategory
{
    public CategoryId CategoryId { get; private set; }
    public Category? Category { get; private set; }

    public EventId EventId { get; private set; }
    public Event? Event { get; private set; }

    private EventCategory(CategoryId categoryId, EventId eventId)
    {
        CategoryId = categoryId;
        EventId = eventId;
    }

    public static EventCategory New(CategoryId categoryId, EventId eventId)
        => new(categoryId, eventId);
}