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

    public async Task InitializeAsync()
    {
        await Context.Categories.AddAsync(_mainCategory);
        await SaveChangesAsync();
    }

    public async Task DisposeAsync()
    {
        Context.Categories.RemoveRange(Context.Categories);
        await SaveChangesAsync();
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
}