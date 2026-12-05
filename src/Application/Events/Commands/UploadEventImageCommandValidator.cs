using FluentValidation;

namespace Application.Events.Commands;

public class UploadEventImageCommandValidator : AbstractValidator<UploadEventImageCommand>
{
    public UploadEventImageCommandValidator()
    {
        RuleFor(x => x.EventId)
            .NotEmpty();

        RuleFor(x => x.OriginalName)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(x => x.FileStream)
            .NotNull();
    }
}