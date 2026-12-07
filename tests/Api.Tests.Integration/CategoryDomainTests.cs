using Domain.Categories;
using Domain.Events;
using FluentAssertions;
using Xunit;

namespace Api.Tests.Integration.Domain;

public class CategoryDomainTests
{
    [Fact]
    public void ShouldCreateCategoryWithTrimmedName()
    {
        // Arrange
        var id = CategoryId.New();

        // Act
        var category = Category.New(id, "   Electronic Music   ");

        // Assert
        category.Id.Should().Be(id);
        category.Name.Should().Be("Electronic Music");
        category.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void ShouldUpdateCategoryName()
    {
        // Arrange
        var category = Category.New(CategoryId.New(), "Concerts");

        // Act
        category.UpdateName("  Live Concerts  ");

        // Assert
        category.Name.Should().Be("Live Concerts");
    }

    [Fact]
    public void ShouldCreateEventDetailsRecordWithValues()
    {
        // Act
        var details = new EventDetails("Green Theater", "Odesa", 350.50m, 14);

        // Assert
        details.Venue.Should().Be("Green Theater");
        details.City.Should().Be("Odesa");
        details.TicketPrice.Should().Be(350.50m);
        details.AgeLimit.Should().Be(14);
    }

    [Fact]
    public void ShouldCreateEmptyEventDetailsWithNullFields()
    {
        // Act
        var details = EventDetails.Empty();

        // Assert
        details.Venue.Should().BeNull();
        details.City.Should().BeNull();
        details.TicketPrice.Should().BeNull();
        details.AgeLimit.Should().BeNull();
    }
}