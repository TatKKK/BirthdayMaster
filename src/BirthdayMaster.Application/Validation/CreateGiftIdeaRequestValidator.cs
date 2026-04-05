using BirthdayMaster.Application.DTOs;
using FluentValidation;

namespace BirthdayMaster.Application.Validation;

public class CreateGiftIdeaRequestValidator : AbstractValidator<CreateGiftIdeaRequest>
{
    public CreateGiftIdeaRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(200).WithMessage("Title must be at most 200 characters.");
        RuleFor(x => x.Description).MaximumLength(2000).WithMessage("Description must be at most 2000 characters.");
        RuleFor(x => x.EstimatedPrice)
            .GreaterThanOrEqualTo(0)
            .When(x => x.EstimatedPrice.HasValue)
            .WithMessage("Estimated price cannot be negative.");
        RuleFor(x => x.Link).MaximumLength(2000).WithMessage("Link must be at most 2000 characters.");
    }
}
