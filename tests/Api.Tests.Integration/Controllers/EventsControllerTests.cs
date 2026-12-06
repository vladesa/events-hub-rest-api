using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Categories;
using Domain.Events;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data;
using Xunit;

namespace Api.Tests.Integration.Controllers;

public class EventsControllerTests(IntegrationTestWebFactory factory)
    : BaseIntegrationTest(factory), IAsyncLifetime
{
    private readonly Category _mainCategory = CategoriesData.MainCategory;
    private readonly Category _secondaryCategory = CategoriesData.SecondaryCategory;
    private readonly Category _extraCategory = CategoriesData.ExtraCategory;
    private Event _mainEvent = null!;

    public async Task InitializeAsync()
    {
        EmailService.SentNotifications.Clear();

        await Context.Categories.AddRangeAsync(_mainCategory, _secondaryCategory, _extraCategory);
        _mainEvent = EventsData.MainEvent(_mainCategory.Id, _secondaryCategory.Id);
        await Context.Events.AddAsync(_mainEvent);
        await SaveChangesAsync();
    }

    public async Task DisposeAsync()
    {
        Context.Events.RemoveRange(Context.Events);
        await SaveChangesAsync();

        Context.Categories.RemoveRange(Context.Categories);
        await SaveChangesAsync();
    }

    [Fact]
    public async Task ShouldListEventsWithAssignedCategories()
    {
        // Act
        var response = await Client.GetAsync("events");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var events = await response.Content.ReadFromJsonAsync<List<EventDto>>();
        events.Should().NotBeNull();
        events.Should().ContainSingle(e => e.Id == _mainEvent.Id.Value);
        events!.First(e => e.Id == _mainEvent.Id.Value).Categories.Should().HaveCount(2);
    }

    [Fact]
    public async Task ShouldGetEventById()
    {
        // Act
        var response = await Client.GetAsync($"events/{_mainEvent.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var dto = await response.Content.ReadFromJsonAsync<EventDto>();
        dto.Should().NotBeNull();
        dto!.Id.Should().Be(_mainEvent.Id.Value);
        dto.Title.Should().Be(_mainEvent.Title);
        dto.Status.Should().Be(nameof(EventStatus.Draft));
    }

    [Fact]
    public async Task ShouldReturnNotFoundWhenEventByIdDoesNotExist()
    {
        // Act
        var response = await Client.GetAsync($"events/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldCreateEventWithCategoriesDetailsAndSendNotification()
    {
        // Arrange
        var request = new CreateEventDto(
            "Stand-up Night in Rivne",
            "Evening of live comedy with local comedians.",
            [_secondaryCategory.Id.Value],
            new EventDetailsDto("City Palace", "Rivne", 400.00m, 18));

        // Act
        var response = await Client.PostAsJsonAsync("events", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var dto = await response.Content.ReadFromJsonAsync<EventDto>();
        dto.Should().NotBeNull();
        dto!.Title.Should().Be(request.Title);
        dto.Details.City.Should().Be("Rivne");

        var dbEntity = await Context.Events
            .AsNoTracking()
            .Include(x => x.Categories)
            .FirstOrDefaultAsync(x => x.Id == new EventId(dto.Id));

        dbEntity.Should().NotBeNull();
        dbEntity!.Categories.Should().ContainSingle(c => c.CategoryId == _secondaryCategory.Id);
        dbEntity.Details.Venue.Should().Be("City Palace");
        dbEntity.Details.TicketPrice.Should().Be(400.00m);

        EmailService.SentNotifications.Should().ContainSingle(n => n.Subject.Contains(request.Title));
    }

    [Fact]
    public async Task ShouldNotCreateEventWhenCategoryNotFound()
    {
        // Arrange
        var missingCategoryId = Guid.NewGuid();
        var request = new CreateEventDto(
            "Ghost Festival",
            "Event with a non-existent category.",
            [missingCategoryId],
            null);

        // Act
        var response = await Client.PostAsJsonAsync("events", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain(missingCategoryId.ToString());
    }

    [Fact]
    public async Task ShouldNotCreateEventWhenTitleAlreadyExists()
    {
        // Arrange
        var request = new CreateEventDto(
            _mainEvent.Title,
            "Duplicate title description.",
            [_mainCategory.Id.Value],
            null);

        // Act
        var response = await Client.PostAsJsonAsync("events", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task ShouldNotCreateEventWhenInputIsInvalid()
    {
        // Arrange
        var request = new CreateEventDto("A", "B", [], null);

        // Act
        var response = await Client.PostAsJsonAsync("events", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldUpdateEventAndResyncCategories()
    {
        // Arrange: замінюємо _secondaryCategory на _extraCategory
        var request = new UpdateEventDto(
            _mainEvent.Id.Value,
            "Kyiv Summer Fest Updated",
            "Updated description with new lineup.",
            [_mainCategory.Id.Value, _extraCategory.Id.Value],
            new EventDetailsDto("Olimpiyskiy", "Kyiv", 1200.00m, 16));

        // Act
        var response = await Client.PutAsJsonAsync("events", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var dbEntity = await Context.Events
            .AsNoTracking()
            .Include(x => x.Categories)
            .FirstAsync(x => x.Id == _mainEvent.Id);

        dbEntity.Title.Should().Be("Kyiv Summer Fest Updated");
        dbEntity.UpdatedAt.Should().NotBeNull();
        dbEntity.Details.Venue.Should().Be("Olimpiyskiy");
        dbEntity.Categories.Select(c => c.CategoryId).Should().BeEquivalentTo([_mainCategory.Id, _extraCategory.Id]);
    }

    [Fact]
    public async Task ShouldDeleteEventAndCascadeLinksAndImages()
    {
        // Arrange: додаємо зображення перед видаленням
        await Context.EventImages.AddAsync(EventImage.New(EventImageId.New(), "poster.png", _mainEvent.Id));
        await SaveChangesAsync();

        // Act
        var response = await Client.DeleteAsync($"events/{_mainEvent.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var dbEvent = await Context.Events.AsNoTracking().FirstOrDefaultAsync(x => x.Id == _mainEvent.Id);
        var dbLinks = await Context.EventCategories.AsNoTracking().Where(x => x.EventId == _mainEvent.Id).ToListAsync();
        var dbImages = await Context.EventImages.AsNoTracking().Where(x => x.EventId == _mainEvent.Id).ToListAsync();

        dbEvent.Should().BeNull();
        dbLinks.Should().BeEmpty();
        dbImages.Should().BeEmpty();
    }

    [Fact]
    public async Task ShouldReturnNotFoundWhenDeletingUnknownEvent()
    {
        // Act
        var response = await Client.DeleteAsync($"events/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldUploadEventImage()
    {
        // Arrange
        using var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent([1, 2, 3, 4]);
        fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("image/png");
        content.Add(fileContent, "file", "poster.png");

        // Act
        var response = await Client.PostAsync($"events/{_mainEvent.Id.Value}/images", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var dto = await response.Content.ReadFromJsonAsync<EventImageDto>();
        dto.Should().NotBeNull();
        dto!.OriginalName.Should().Be("poster.png");
        dto.Path.Should().Be($"{_mainEvent.Id.Value}/{dto.Id}.png");

        var dbImage = await Context.EventImages
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == new EventImageId(dto.Id));
        dbImage.Should().NotBeNull();
    }

    [Fact]
    public async Task ShouldChangeEventStatusAndRecordHistory()
    {
        // Arrange
        var request = new ChangeEventStatusDto(EventStatus.Published, "Approved by moderator");

        // Act
        var patchResponse = await Client.PatchAsJsonAsync($"events/{_mainEvent.Id.Value}/status", request);

        // Assert
        patchResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var updatedDto = await patchResponse.Content.ReadFromJsonAsync<EventDto>();
        updatedDto.Should().NotBeNull();
        updatedDto!.Status.Should().Be(nameof(EventStatus.Published));

        var historyResponse = await Client.GetAsync($"events/{_mainEvent.Id.Value}/status-history");
        historyResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var history = await historyResponse.Content.ReadFromJsonAsync<List<EventStatusHistoryDto>>();
        history.Should().NotBeNull();
        history.Should().ContainSingle();
        history![0].OldStatus.Should().Be(nameof(EventStatus.Draft));
        history[0].NewStatus.Should().Be(nameof(EventStatus.Published));
        history[0].Reason.Should().Be("Approved by moderator");
    }

    [Fact]
    public async Task ShouldReturnBadRequestWhenStatusTransitionIsInvalid()
    {
        // Arrange
        var request = new ChangeEventStatusDto(EventStatus.Draft, "No-op transition");

        // Act
        var response = await Client.PatchAsJsonAsync($"events/{_mainEvent.Id.Value}/status", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldReturnNotFoundWhenChangingStatusOfUnknownEvent()
    {
        // Arrange
        var request = new ChangeEventStatusDto(EventStatus.Published, "Publish missing event");

        // Act
        var response = await Client.PatchAsJsonAsync($"events/{Guid.NewGuid()}/status", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}