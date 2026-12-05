using Domain.Events;

namespace Api.Dtos;

public record EventDetailsDto(
    string? Venue,
    string? City,
    decimal? TicketPrice,
    int? AgeLimit)
{
    public static EventDetailsDto FromDomainModel(EventDetails details)
        => new(details.Venue, details.City, details.TicketPrice, details.AgeLimit);

    public EventDetails ToDomainModel()
        => new(Venue, City, TicketPrice, AgeLimit);
}

public record EventImageDto(
    Guid Id,
    string OriginalName,
    string Path)
{
    public static EventImageDto FromDomainModel(EventImage image)
        => new(image.Id.Value, image.OriginalName, image.GetStoragePath());
}

public record EventDto(
    Guid Id,
    string Title,
    string Description,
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
            entity.CreatedAt,
            entity.UpdatedAt,
            EventDetailsDto.FromDomainModel(entity.Details),
            entity.Categories
                .Where(ec => ec.Category != null)
                .Select(ec => CategoryDto.FromDomainModel(ec.Category!))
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