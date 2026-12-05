using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Events.Exceptions;
using Domain.Events;
using LanguageExt;
using MediatR;

namespace Application.Events.Commands;

public record UploadEventImageCommand : IRequest<Either<EventException, EventImage>>
{
    public required Guid EventId { get; init; }
    public required string OriginalName { get; init; }
    public required Stream FileStream { get; init; }
}

public class UploadEventImageCommandHandler(
    IEventRepository eventRepository,
    IFileStorage fileStorage)
    : IRequestHandler<UploadEventImageCommand, Either<EventException, EventImage>>
{
    public async Task<Either<EventException, EventImage>> Handle(
        UploadEventImageCommand request,
        CancellationToken cancellationToken)
    {
        var eventId = new EventId(request.EventId);
        var existingEvent = await eventRepository.GetByIdAsync(eventId, cancellationToken);

        return await existingEvent.Match(
            e => UploadImage(e, request.OriginalName, request.FileStream, cancellationToken),
            () => Task.FromResult<Either<EventException, EventImage>>(new EventNotFoundException(eventId)));
    }

    private async Task<Either<EventException, EventImage>> UploadImage(
        Event entity,
        string originalName,
        Stream fileStream,
        CancellationToken cancellationToken)
    {
        try
        {
            var image = EventImage.New(EventImageId.New(), originalName, entity.Id);
            var created = await eventRepository.AddImageAsync(image, cancellationToken);

            await fileStorage.UploadAsync(created.GetStoragePath(), fileStream, cancellationToken);

            return created;
        }
        catch (Exception exception)
        {
            return new UnhandledEventException(entity.Id, exception);
        }
    }
}