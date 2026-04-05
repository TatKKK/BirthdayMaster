using BirthdayMaster.Application.DTOs;
using FluentValidation;

namespace BirthdayMaster.Application.Validation;

public class UpdatePersonRequestValidator : AbstractValidator<UpdatePersonRequest>
{
    public UpdatePersonRequestValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(100).WithMessage("First name must be at most 100 characters.");
        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(100).WithMessage("Last name must be at most 100 characters.");
        RuleFor(x => x.BirthDate)
            .NotEmpty()
            .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow.Date))
            .WithMessage("Birth date cannot be in the future.");
        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("Category is required.")
            .MaximumLength(50).WithMessage("Category must be at most 50 characters.");
        RuleFor(x => x.Email)
            .MaximumLength(256)
            .EmailAddress().WithMessage("Email format is invalid.")
            .When(x => !string.IsNullOrWhiteSpace(x.Email));
        RuleFor(x => x.Phone).MaximumLength(30).WithMessage("Phone must be at most 30 characters.");
        RuleFor(x => x.Notes).MaximumLength(2000).WithMessage("Notes must be at most 2000 characters.");
        RuleFor(x => x.FavoriteColor).MaximumLength(50).WithMessage("Favorite color must be at most 50 characters.");
    }
}
