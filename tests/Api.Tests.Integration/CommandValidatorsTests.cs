using Application.Categories.Commands;
using Application.Events.Commands;
using Domain.Events;
using FluentAssertions;
using Xunit;

namespace Api.Tests.Integration.Domain;

public class CommandValidatorsTests
{
    [Fact]
    public void ShouldPassCreateCategoryValidatorWhenNameIsValid()
    {
        var validator = new CreateCategoryCommandValidator();
        var result = validator.Validate(new CreateCategoryCommand { Name = "Festivals" });

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void ShouldFailCreateCategoryValidatorWhenNameIsEmpty()
    {
        var validator = new CreateCategoryCommandValidator();
        var result = validator.Validate(new CreateCategoryCommand { Name = "   " });

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void ShouldFailChangeEventStatusValidatorWhenCancellingWithoutReason()
    {
        var validator = new ChangeEventStatusCommandValidator();
        var command = new ChangeEventStatusCommand
        {
            EventId = Guid.NewGuid(),
            NewStatus = EventStatus.Cancelled,
            Reason = null
        };

        var result = validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(ChangeEventStatusCommand.Reason));
    }

    [Fact]
    public void ShouldPassChangeEventStatusValidatorWhenCancellingWithReason()
    {
        var validator = new ChangeEventStatusCommandValidator();
        var command = new ChangeEventStatusCommand
        {
            EventId = Guid.NewGuid(),
            NewStatus = EventStatus.Cancelled,
            Reason = "Rescheduled due to weather conditions"
        };

        var result = validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }
}