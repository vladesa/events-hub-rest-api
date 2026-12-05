namespace Domain.Events;

public record EventDetails(
    string? Venue,
    string? City,
    decimal? TicketPrice,
    int? AgeLimit)
{
    public static EventDetails Empty() => new(null, null, null, null);
}