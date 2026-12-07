using Domain.Events;
using FluentAssertions;
using Xunit;

namespace Api.Tests.Integration.Domain;

public class EventDomainTests
{
    [Fact]
    public void ShouldCreateNewEventInDraftStatusWithTrimmedFields()
    {
        // Arrange
        var id = EventId.New();
        var details = new EventDetails("  Palace of Culture ", " Kyiv ", 500m, 16);

        // Act
        var ev = Event.New(id, "  Summer Rock Fest  ", "  Open-air festival  ", details);

        // Assert
        ev.Id.Should().Be(id);
        ev.Title.Should().Be("Summer Rock Fest");
        ev.Description.Should().Be("Open-air festival");
        ev.Status.Should().Be(EventStatus.Draft);
        ev.UpdatedAt.Should().BeNull();
        ev.Details.Venue.Should().Be("Palace of Culture");
        ev.Details.City.Should().Be("Kyiv");
        ev.Details.TicketPrice.Should().Be(500m);
        ev.Details.AgeLimit.Should().Be(16);
    }

    [Fact]
    public void ShouldUpdateEventDetailsAndSetUpdatedAt()
    {
        // Arrange
        var ev = Event.New(
            EventId.New(),
            "Initial Title",
            "Initial Description",
            new EventDetails("Club A", "Rivne", 200m, 18));

        var newDetails = new EventDetails("Arena B", "Lviv", 450m, 12);

        // Act
        ev.Update("  Updated Title ", " Updated Description  ", newDetails);

        // Assert
        ev.Title.Should().Be("Updated Title");
        ev.Description.Should().Be("Updated Description");
        ev.Details.Should().Be(newDetails);
        ev.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void ShouldTransitionFromDraftToPublishedAndRecordHistory()
    {
        // Arrange
        var ev = Event.New(
            EventId.New(),
            "Tech Conference",
            "Annual developer meetup.",
            new EventDetails("Expo Center", "Kyiv", 1000m, 16));

        // Act
        var historyEntry = ev.ChangeStatus(EventStatus.Published, "Approved by admin");

        // Assert
        ev.Status.Should().Be(EventStatus.Published);
        ev.UpdatedAt.Should().NotBeNull();
        ev.StatusHistory.Should().ContainSingle();
        historyEntry.OldStatus.Should().Be(EventStatus.Draft);
        historyEntry.NewStatus.Should().Be(EventStatus.Published);
        historyEntry.Reason.Should().Be("Approved by admin");
    }

    [Theory]
    [InlineData(EventStatus.Draft, EventStatus.Draft)]
    [InlineData(EventStatus.Published, EventStatus.Published)]
    [InlineData(EventStatus.Cancelled, EventStatus.Draft)]
    [InlineData(EventStatus.Completed, EventStatus.Draft)]
    public void ShouldThrowWhenTransitionIsNotAllowed(EventStatus initialStatus, EventStatus targetStatus)
    {
        // Arrange
        var ev = Event.New(
            EventId.New(),
            "Test Event",
            "Description",
            new EventDetails("Venue", "City", 100m, 0));

        if (initialStatus != EventStatus.Draft)
        {
            ev.ChangeStatus(initialStatus, "Setup initial state");
        }

        // Act
        var act = () => ev.ChangeStatus(targetStatus, "Invalid transition");

        // Assert
        act.Should().Throw<InvalidOperationException>();
    }
}