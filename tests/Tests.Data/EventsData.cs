using Domain.Categories;
using Domain.Events;

namespace Tests.Data;

public static class EventsData
{
    public static Event MainEvent(params CategoryId[] categoryIds)
    {
        var entity = Event.New(
            EventId.New(),
            "Kyiv Summer Fest",
            "Annual open-air music festival with Ukrainian indie bands.",
            new EventDetails("VDNH", "Kyiv", 850.00m, 16));

        foreach (var categoryId in categoryIds)
        {
            entity.Categories.Add(EventCategory.New(categoryId, entity.Id));
        }

        return entity;
    }
}