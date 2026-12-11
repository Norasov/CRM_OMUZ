using Application.DTOs.Auth;
using FluentValidation;

namespace Application.Validators.Auth;

public class ForgotPasswordValidator : AbstractValidator<ForgotPasswordDto>
{
    public ForgotPasswordValidator()
    {
        RuleFor(x => x.Email).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Email-ро ворид кунед")
            .EmailAddress().WithMessage("Email нодуруст аст");
    }
}

public class ResetPasswordValidator : AbstractValidator<ResetPasswordDto>
{
    public ResetPasswordValidator()
    {
        RuleFor(x => x.Email).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Email-ро ворид кунед")
            .EmailAddress().WithMessage("Email нодуруст аст");
        RuleFor(x => x.Token).NotEmpty().WithMessage("Token нест");
        RuleFor(x => x.NewPassword)
            .MinimumLength(6).WithMessage("Парол на камтар аз 6 аломат")
            .Matches("[0-9]").WithMessage("Парол бояд ақаллан як рақам дошта бошад");
    }
}

public class ChangePasswordValidator : AbstractValidator<ChangePasswordDto>
{
    public ChangePasswordValidator()
    {
        RuleFor(x => x.CurrentPassword).NotEmpty().WithMessage("Пароли ҳозираро ворид кунед");
        RuleFor(x => x.NewPassword)
            .MinimumLength(6).WithMessage("Парол на камтар аз 6 аломат")
            .Matches("[0-9]").WithMessage("Парол бояд ақаллан як рақам дошта бошад");
    }
}
