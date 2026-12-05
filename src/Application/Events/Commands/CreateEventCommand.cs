using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Events.Exceptions;
using Domain.Categories;
using Domain.Events;
using LanguageExt;
using MediatR;

namespace Application.Events.Commands;

public record CreateEventCommand : IRequest<Either<EventException, Event>>
{
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required IReadOnlyList<Guid> CategoryIds { get; init; }
    public EventDetails? Details { get; init; }
}

public class CreateEventCommandHandler(
    IEventRepository eventRepository,
    ICategoryRepository categoryRepository,
    IEmailSendingService emailSendingService)
    : IRequestHandler<CreateEventCommand, Either<EventException, Event>>
{
    public async Task<Either<EventException, Event>> Handle(
        CreateEventCommand request,
        CancellationToken cancellationToken)
    {
        var existingEvent = await eventRepository.GetByTitleAsync(request.Title, cancellationToken);

        return await existingEvent.Match(
            e => Task.FromResult<Either<EventException, Event>>(new EventAlreadyExistsException(e.Id)),
            () => CheckCategoriesAndCreate(request, cancellationToken));
    }

    private async Task<Either<EventException, Event>> CheckCategoriesAndCreate(
        CreateEventCommand request,
        CancellationToken cancellationToken)
    {
        var requestedIds = request.CategoryIds
            .Distinct()
            .Select(id => new CategoryId(id))
            .ToList();

        var existingCategories = await categoryRepository.GetByIdsAsync(requestedIds, cancellationToken);
        var existingIds = existingCategories.Select(c => c.Id).ToHashSet();
        var missingIds = requestedIds.Where(id => !existingIds.Contains(id)).ToList();

        if (missingIds.Count != 0)
        {
            return new EventCategoriesNotFoundException(EventId.Empty(), missingIds);
        }

        try
        {
            var entity = Event.New(EventId.New(), request.Title, request.Description, request.Details);

            foreach (var categoryId in requestedIds)
            {
                entity.Categories.Add(EventCategory.New(categoryId, entity.Id));
            }

            var created = await eventRepository.AddAsync(entity, cancellationToken);

            await emailSendingService.SendNotificationAsync(
                $"New event: {created.Title}",
                $"Event '{created.Title}' has been published.",
                cancellationToken);

            return created;
        }
        catch (Exception exception)
        {
            return new UnhandledEventException(EventId.Empty(), exception);
        }
    }
}