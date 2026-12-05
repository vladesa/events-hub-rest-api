using Domain.Events;

namespace Application.Common.Interfaces.Queries;

public interface IEventQueries
{
    Task<IReadOnlyList<Event>> GetAllAsync(CancellationToken cancellationToken);
}