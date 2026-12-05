using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Categories;
using Domain.Events;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class EventRepository(ApplicationDbContext context)
    : IEventRepository, IEventQueries
{
    public async Task<IReadOnlyList<Event>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await context.Events
            .AsNoTracking()
            .Include(x => x.Categories)
                .ThenInclude(x => x.Category)
            .Include(x => x.Images)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Event>> SearchAsync(
        string? search,
        CategoryId? categoryId,
        string? city,
        EventStatus? status,
        CancellationToken cancellationToken)
    {
        var query = context.Events
            .AsNoTracking()
            .Include(x => x.Categories)
                .ThenInclude(c => c.Category)
            .Include(x => x.Images)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalizedSearch = search.Trim().ToLower();
            query = query.Where(x =>
                x.Title.ToLower().Contains(normalizedSearch) ||
                x.Description.ToLower().Contains(normalizedSearch));
        }

        if (categoryId is not null)
        {
            query = query.Where(x => x.Categories.Any(c => c.CategoryId == categoryId));
        }

        if (!string.IsNullOrWhiteSpace(city))
        {
            var normalizedCity = city.Trim().ToLower();
            query = query.Where(x =>
                x.Details.City != null &&
                x.Details.City.ToLower().Contains(normalizedCity));
        }

        if (status is not null)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        return await query
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Event> AddAsync(Event entity, CancellationToken cancellationToken)
    {
        await context.Events.AddAsync(entity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<Event> UpdateAsync(Event entity, CancellationToken cancellationToken)
    {
        context.Events.Update(entity);
        await context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<Event> DeleteAsync(Event entity, CancellationToken cancellationToken)
    {
        context.Events.Remove(entity);
        await context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<Option<Event>> GetByIdAsync(EventId id, CancellationToken cancellationToken)
    {
        var entity = await context.Events
            .Include(x => x.Categories)
                .ThenInclude(x => x.Category)
            .Include(x => x.Images)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity ?? Option<Event>.None;
    }

    public async Task<Option<Event>> GetByTitleAsync(string title, CancellationToken cancellationToken)
    {
        var normalized = title.Trim().ToLower();
        var entity = await context.Events
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Title.ToLower() == normalized, cancellationToken);

        return entity ?? Option<Event>.None;
    }

    public async Task<EventImage> AddImageAsync(EventImage image, CancellationToken cancellationToken)
    {
        await context.EventImages.AddAsync(image, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return image;
    }

    public async Task<Option<Event>> GetByIdWithHistoryAsync(EventId id, CancellationToken cancellationToken)
    {
        var entity = await context.Events
            .AsNoTracking()
            .Include(x => x.StatusHistory.OrderByDescending(h => h.ChangedAt))
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity ?? Option<Event>.None;
    }

    public async Task<EventStatusHistory> AddStatusHistoryAsync(
        EventStatusHistory history,
        CancellationToken cancellationToken)
    {
        await context.EventStatusHistories.AddAsync(history, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return history;
    }
}