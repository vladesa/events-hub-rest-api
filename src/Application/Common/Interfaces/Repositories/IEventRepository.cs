using Domain.Events;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IEventRepository
{
    Task<Event> AddAsync(Event entity, CancellationToken cancellationToken);
    Task<Event> UpdateAsync(Event entity, CancellationToken cancellationToken);
    Task<Event> DeleteAsync(Event entity, CancellationToken cancellationToken);
    Task<Option<Event>> GetByIdAsync(EventId id, CancellationToken cancellationToken);
    Task<Option<Event>> GetByIdWithHistoryAsync(EventId id, CancellationToken cancellationToken);
    Task<Option<Event>> GetByTitleAsync(string title, CancellationToken cancellationToken);
    Task<EventImage> AddImageAsync(EventImage image, CancellationToken cancellationToken);
    Task<EventStatusHistory> AddStatusHistoryAsync(EventStatusHistory history, CancellationToken cancellationToken);
}