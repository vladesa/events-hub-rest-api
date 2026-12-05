using Domain.Events;

namespace Api.Dtos;

public record EventDetailsDto(
    string? Venue,
    string? City,
    decimal? TicketPrice,
    int? AgeLimit)
{
    public static EventDetailsDto FromDomainModel(EventDetails details)
        => new(
            details.Venue,
            details.City,
            details.TicketPrice,
            details.AgeLimit);

    public EventDetails ToDomainModel()
        => new(
            Venue,
            City,
            TicketPrice,
            AgeLimit);
}

public record EventImageDto(
    Guid Id,
    string OriginalName,
    string Path)
{
    public static EventImageDto FromDomainModel(EventImage image)
        => new(
            image.Id.Value,
            image.OriginalName,
            $"{image.EventId.Value}/{image.Id.Value}{System.IO.Path.GetExtension(image.OriginalName)}");
}

public record EventStatusHistoryDto(
    Guid Id,
    Guid EventId,
    string OldStatus,
    string NewStatus,
    string? Reason,
    DateTime ChangedAt)
{
    public static EventStatusHistoryDto FromDomainModel(EventStatusHistory history)
        => new(
            history.Id.Value,
            history.EventId.Value,
            history.OldStatus.ToString(),
            history.NewStatus.ToString(),
            history.Reason,
            history.ChangedAt);
}

public record EventDto(
    Guid Id,
    string Title,
    string Description,
    string Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    EventDetailsDto Details,
    IReadOnlyList<CategoryDto> Categories,
    IReadOnlyList<EventImageDto> Images)
{
    public static EventDto FromDomainModel(Event entity)
        => new(
            entity.Id.Value,
            entity.Title,
            entity.Description,
            entity.Status.ToString(),
            entity.CreatedAt,
            entity.UpdatedAt,
            EventDetailsDto.FromDomainModel(entity.Details),
            entity.Categories
                .Where(c => c.Category is not null)
                .Select(c => CategoryDto.FromDomainModel(c.Category!))
                .ToList(),
            entity.Images
                .Select(EventImageDto.FromDomainModel)
                .ToList());
}

public record CreateEventDto(
    string Title,
    string Description,
    IReadOnlyList<Guid> CategoryIds,
    EventDetailsDto? Details);

public record UpdateEventDto(
    Guid Id,
    string Title,
    string Description,
    IReadOnlyList<Guid> CategoryIds,
    EventDetailsDto? Details);

public record ChangeEventStatusDto(
    EventStatus NewStatus,
    string? Reason);