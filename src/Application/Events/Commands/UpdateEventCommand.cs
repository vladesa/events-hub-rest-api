using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Events.Exceptions;
using Domain.Categories;
using Domain.Events;
using LanguageExt;
using MediatR;

namespace Application.Events.Commands;

public record UpdateEventCommand : IRequest<Either<EventException, Event>>
{
    public required Guid EventId { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required IReadOnlyList<Guid> CategoryIds { get; init; }
    public EventDetails? Details { get; init; }
}

public class UpdateEventCommandHandler(
    IApplicationDbContext dbContext,
    IEventRepository eventRepository,
    ICategoryRepository categoryRepository)
    : IRequestHandler<UpdateEventCommand, Either<EventException, Event>>
{
    public async Task<Either<EventException, Event>> Handle(
        UpdateEventCommand request,
        CancellationToken cancellationToken)
    {
        var eventId = new EventId(request.EventId);
        using var transaction = await dbContext.BeginTransactionAsync(cancellationToken);

        try
        {
            var existingEvent = await eventRepository.GetByIdAsync(eventId, cancellationToken);

            var result = await existingEvent.Match(
                e => CheckTitleAndUpdate(e, request, cancellationToken),
                () => Task.FromResult<Either<EventException, Event>>(new EventNotFoundException(eventId)));

            if (result.IsRight)
            {
                transaction.Commit();
            }
            else
            {
                transaction.Rollback();
            }

            return result;
        }
        catch (Exception exception)
        {
            transaction.Rollback();
            return new UnhandledEventException(eventId, exception);
        }
    }

    private async Task<Either<EventException, Event>> CheckTitleAndUpdate(
        Event entity,
        UpdateEventCommand request,
        CancellationToken cancellationToken)
    {
        var duplicate = await eventRepository.GetByTitleAsync(request.Title, cancellationToken);

        return await duplicate.Match(
            d => d.Id == entity.Id
                ? SyncCategoriesAndUpdate(entity, request, cancellationToken)
                : Task.FromResult<Either<EventException, Event>>(new EventAlreadyExistsException(d.Id)),
            () => SyncCategoriesAndUpdate(entity, request, cancellationToken));
    }

    private async Task<Either<EventException, Event>> SyncCategoriesAndUpdate(
        Event entity,
        UpdateEventCommand request,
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
            return new EventCategoriesNotFoundException(entity.Id, missingIds);
        }

        entity.Update(request.Title, request.Description, request.Details ?? EventDetails.Empty());

        var requestedSet = requestedIds.ToHashSet();

       
        var toRemove = entity.Categories
            .Where(ec => !requestedSet.Contains(ec.CategoryId))
            .ToList();

        foreach (var link in toRemove)
        {
            entity.Categories.Remove(link);
        }

        
        var currentIds = entity.Categories.Select(ec => ec.CategoryId).ToHashSet();
        foreach (var categoryId in requestedIds.Where(id => !currentIds.Contains(id)))
        {
            entity.Categories.Add(EventCategory.New(categoryId, entity.Id));
        }

        return await eventRepository.UpdateAsync(entity, cancellationToken);
    }
}