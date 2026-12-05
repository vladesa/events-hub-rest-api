namespace Domain.Events;

public record EventImageId(Guid Value)
{
    public static EventImageId New() => new(Guid.NewGuid());
    public static EventImageId Empty() => new(Guid.Empty);
    public override string ToString() => Value.ToString();
}