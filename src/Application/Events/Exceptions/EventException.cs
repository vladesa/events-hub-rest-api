using Domain.Categories;
using Domain.Events;

namespace Application.Events.Exceptions;

public abstract class EventException(
    EventId eventId,
    string message,
    Exception? innerException = null)
    : Exception(message, innerException)
{
    public EventId EventId { get; } = eventId;
}

public class EventAlreadyExistsException(EventId eventId)
    : EventException(eventId, $"Event with id '{eventId}' already exists.");

public class EventNotFoundException(EventId eventId)
    : EventException(eventId, $"Event with id '{eventId}' not found.");

public class EventCategoriesNotFoundException(EventId eventId, IReadOnlyList<CategoryId> missingCategoryIds)
    : EventException(
        eventId,
        $"Categories not found: {string.Join(", ", missingCategoryIds.Select(x => x.Value))}.")
{
    public IReadOnlyList<CategoryId> MissingCategoryIds { get; } = missingCategoryIds;
}

public class InvalidEventStatusTransitionException(
    EventId eventId,
    EventStatus currentStatus,
    EventStatus targetStatus)
    : EventException(
        eventId,
        $"Cannot change status of event '{eventId.Value}' from '{currentStatus}' to '{targetStatus}'.");

public class UnhandledEventException(EventId eventId, Exception innerException)
    : EventException(eventId, "Unexpected error occurred while processing event.", innerException);