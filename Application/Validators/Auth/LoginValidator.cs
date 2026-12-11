using Application.DTOs.Auth;
using FluentValidation;

namespace Application.Validators.Auth;

public class LoginValidator : AbstractValidator<LoginDto>
{
    public LoginValidator()
    {
        RuleFor(x => x.UserName).NotEmpty().WithMessage("Логин ё email-ро ворид кунед");
        RuleFor(x => x.Password).NotEmpty().WithMessage("Паролро ворид кунед");
    }
}
