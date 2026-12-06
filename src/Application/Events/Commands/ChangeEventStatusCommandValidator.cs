using Domain.Events;
using FluentValidation;

namespace Application.Events.Commands;

public class ChangeEventStatusCommandValidator : AbstractValidator<ChangeEventStatusCommand>
{
    public ChangeEventStatusCommandValidator()
    {
        RuleFor(x => x.EventId)
            .NotEmpty();

        RuleFor(x => x.NewStatus)
            .IsInEnum();

        RuleFor(x => x.Reason)
            .MaximumLength(500);

        RuleFor(x => x.Reason)
            .NotEmpty()
            .WithMessage("Reason is required when cancelling an event.")
            .When(x => x.NewStatus == EventStatus.Cancelled);
    }
}