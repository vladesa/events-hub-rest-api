using Application.Common.Interfaces.Repositories;
using Application.Events.Exceptions;
using Domain.Events;
using LanguageExt;
using MediatR;

namespace Application.Events.Commands;

public record DeleteEventCommand : IRequest<Either<EventException, Event>>
{
    public required Guid EventId { get; init; }
}

public class DeleteEventCommandHandler(
    IEventRepository eventRepository)
    : IRequestHandler<DeleteEventCommand, Either<EventException, Event>>
{
    public async Task<Either<EventException, Event>> Handle(
        DeleteEventCommand request,
        CancellationToken cancellationToken)
    {
        var eventId = new EventId(request.EventId);
        var existingEvent = await eventRepository.GetByIdAsync(eventId, cancellationToken);

        return await existingEvent.Match(
            e => DeleteEntity(e, cancellationToken),
            () => Task.FromResult<Either<EventException, Event>>(new EventNotFoundException(eventId)));
    }

    private async Task<Either<EventException, Event>> DeleteEntity(
        Event entity,
        CancellationToken cancellationToken)
    {
        try
        {
            return await eventRepository.DeleteAsync(entity, cancellationToken);
        }
        catch (Exception exception)
        {
            return new UnhandledEventException(entity.Id, exception);
        }
    }
}