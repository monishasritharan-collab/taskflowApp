using FluentValidation;
using api.Application.Auth.Dtos;

namespace api.Application.Auth.Validators;

public sealed class UserRequestValidator : AbstractValidator<UserRequest>
{
    public UserRequestValidator()
    {
        RuleFor(x => x.Email)
        .NotEmpty()
        .EmailAddress()
        .MaximumLength(256);

        RuleFor(x => x.Password)
        .NotEmpty()
        .MinimumLength(8)
        .MaximumLength(50);
    }
}