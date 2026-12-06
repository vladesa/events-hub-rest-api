using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Categories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data;
using Xunit;

namespace Api.Tests.Integration.Controllers;

public class CategoriesControllerTests(IntegrationTestWebFactory factory)
    : BaseIntegrationTest(factory), IAsyncLifetime
{
    private readonly Category _mainCategory = CategoriesData.MainCategory;
    private readonly Category _secondaryCategory = CategoriesData.SecondaryCategory;

    public async Task InitializeAsync()
    {
        await Context.Categories.AddRangeAsync(_mainCategory, _secondaryCategory);
        await SaveChangesAsync();
    }

    public async Task DisposeAsync()
    {
        Context.Categories.RemoveRange(Context.Categories);
        await SaveChangesAsync();
    }

    [Fact]
    public async Task ShouldGetAllCategories()
    {
        // Act
        var response = await Client.GetAsync("categories");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var categories = await response.Content.ReadFromJsonAsync<List<CategoryDto>>();
        categories.Should().NotBeNull();
        categories.Should().HaveCount(2);
    }

    [Fact]
    public async Task ShouldCreateCategory()
    {
        // Arrange
        var request = new CreateCategoryDto("Theater");

        // Act
        var response = await Client.PostAsJsonAsync("categories", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var dto = await response.Content.ReadFromJsonAsync<CategoryDto>();
        dto.Should().NotBeNull();
        dto!.Name.Should().Be("Theater");

        var dbEntity = await Context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == new CategoryId(dto.Id));
        dbEntity.Should().NotBeNull();
        dbEntity!.Name.Should().Be("Theater");
    }

    [Fact]
    public async Task ShouldNotCreateCategoryWhenNameAlreadyExists()
    {
        // Arrange
        var request = new CreateCategoryDto(_mainCategory.Name);

        // Act
        var response = await Client.PostAsJsonAsync("categories", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task ShouldNotCreateCategoryWhenInputIsInvalid()
    {
        // Arrange
        var request = new CreateCategoryDto(string.Empty);

        // Act
        var response = await Client.PostAsJsonAsync("categories", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldGetExistingCategoryById()
    {
        // Act
        var response = await Client.GetAsync($"categories/{_mainCategory.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var dto = await response.Content.ReadFromJsonAsync<CategoryDto>();
        dto.Should().NotBeNull();
        dto!.Id.Should().Be(_mainCategory.Id.Value);
        dto.Name.Should().Be(_mainCategory.Name);
    }

    [Fact]
    public async Task ShouldReturnNotFoundWhenCategoryDoesNotExist()
    {
        // Act
        var response = await Client.GetAsync($"categories/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldUpdateCategory()
    {
        // Arrange
        var request = new UpdateCategoryDto(_mainCategory.Id.Value, "Live Concerts");

        // Act
        var response = await Client.PutAsJsonAsync("categories", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var dto = await response.Content.ReadFromJsonAsync<CategoryDto>();
        dto.Should().NotBeNull();
        dto!.Name.Should().Be("Live Concerts");

        var dbEntity = await Context.Categories
            .AsNoTracking()
            .FirstAsync(x => x.Id == _mainCategory.Id);
        dbEntity.Name.Should().Be("Live Concerts");
    }

    [Fact]
    public async Task ShouldNotUpdateCategoryWhenDuplicateNameExists()
    {
        // Arrange
        var request = new UpdateCategoryDto(_mainCategory.Id.Value, _secondaryCategory.Name);

        // Act
        var response = await Client.PutAsJsonAsync("categories", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task ShouldDeleteCategory()
    {
        // Act
        var response = await Client.DeleteAsync($"categories/{_secondaryCategory.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var dbEntity = await Context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == _secondaryCategory.Id);
        dbEntity.Should().BeNull();
    }

    [Fact]
    public async Task ShouldReturnNotFoundWhenDeletingUnknownCategory()
    {
        // Act
        var response = await Client.DeleteAsync($"categories/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
    [Fact]
    public async Task ShouldFilterCategoriesBySearchTerm()
    {
        // Act
        var response = await Client.GetAsync($"categories?search={_secondaryCategory.Name[..3]}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var categories = await response.Content.ReadFromJsonAsync<List<CategoryDto>>();
        categories.Should().NotBeNull();
        categories.Should().Contain(c => c.Id == _secondaryCategory.Id.Value);
    }
}