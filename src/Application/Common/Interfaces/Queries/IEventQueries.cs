using Domain.Categories;
using Domain.Events;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IEventQueries
{
    Task<IReadOnlyList<Event>> GetAllAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<Event>> SearchAsync(
        string? search,
        CategoryId? categoryId,
        string? city,
        EventStatus? status,
        CancellationToken cancellationToken);
    Task<Option<Event>> GetByIdAsync(EventId id, CancellationToken cancellationToken);
}