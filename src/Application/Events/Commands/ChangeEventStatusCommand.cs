using Application.Common.Interfaces.Repositories;
using Application.Events.Exceptions;
using Domain.Events;
using LanguageExt;
using MediatR;

namespace Application.Events.Commands;

public record ChangeEventStatusCommand : IRequest<Either<EventException, Event>>
{
    public required Guid EventId { get; init; }
    public required EventStatus NewStatus { get; init; }
    public string? Reason { get; init; }
}

public class ChangeEventStatusCommandHandler(
    IEventRepository eventRepository)
    : IRequestHandler<ChangeEventStatusCommand, Either<EventException, Event>>
{
    public async Task<Either<EventException, Event>> Handle(
        ChangeEventStatusCommand request,
        CancellationToken cancellationToken)
    {
        var eventId = new EventId(request.EventId);
        var existingEvent = await eventRepository.GetByIdAsync(eventId, cancellationToken);

        return await existingEvent.Match(
            ev => UpdateStatus(ev, request.NewStatus, request.Reason, cancellationToken),
            () => Task.FromResult<Either<EventException, Event>>(new EventNotFoundException(eventId)));
    }

    private async Task<Either<EventException, Event>> UpdateStatus(
        Event entity,
        EventStatus newStatus,
        string? reason,
        CancellationToken cancellationToken)
    {
        if (!entity.CanTransitionTo(newStatus))
        {
            return new InvalidEventStatusTransitionException(entity.Id, entity.Status, newStatus);
        }

        try
        {
            var historyEntry = entity.ChangeStatus(newStatus, reason);
            await eventRepository.AddStatusHistoryAsync(historyEntry, cancellationToken);
            await eventRepository.UpdateAsync(entity, cancellationToken);
            return entity;
        }
        catch (Exception exception)
        {
            return new UnhandledEventException(entity.Id, exception);
        }
    }
}