using FluentValidation;
using Sigecur.Api.Application.Users.DTOs;

namespace Sigecur.Api.Application.Users.Validators;

public sealed class CreateUserValidator : AbstractValidator<CreateUserDto>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Email must be a valid email address")
            .MaximumLength(255);

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters")
            .MaximumLength(64).WithMessage("Password must not exceed 64 characters")
            .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$")
            .WithMessage("Password must contain at least one uppercase letter, one lowercase letter, and one number");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required")
            .MinimumLength(2).MaximumLength(50);

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required")
            .MinimumLength(2).MaximumLength(50);
    }
}

public sealed class UpdateUserValidator : AbstractValidator<UpdateUserDto>
{
    public UpdateUserValidator()
    {
        When(x => x.FirstName is not null, () =>
        {
            RuleFor(x => x.FirstName!).MinimumLength(2).MaximumLength(50);
        });

        When(x => x.LastName is not null, () =>
        {
            RuleFor(x => x.LastName!).MinimumLength(2).MaximumLength(50);
        });
    }
}
