using Application.DTOs.Auth;
using Domain.Constants;
using FluentValidation;

namespace Application.Validators.Auth;

public class RegisterValidator : AbstractValidator<RegisterDto>
{
    public RegisterValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Номро ворид кунед")
            .MaximumLength(100).WithMessage("Ном то 100 ҳарф");
        RuleFor(x => x.UserName)
            .Length(3, 50).WithMessage("Логин бояд 3–50 аломат бошад")
            .Matches("^[a-zA-Z0-9_.]+$").WithMessage("Логин: фақат ҳарфи лотинӣ, рақам, _ ё .");
        RuleFor(x => x.Email).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Email-ро ворид кунед")
            .EmailAddress().WithMessage("Email нодуруст аст");
        RuleFor(x => x.PhoneNumber).MaximumLength(20).WithMessage("Телефон то 20 аломат");
        RuleFor(x => x.Password)
            .MinimumLength(6).WithMessage("Парол на камтар аз 6 аломат")
            .Matches("[0-9]").WithMessage("Парол бояд ақаллан як рақам дошта бошад");
        RuleFor(x => x.Role).Must(r => Roles.All.Contains(r))
            .WithMessage($"Нақш бояд яке аз инҳо бошад: {string.Join(", ", Roles.All)}");
    }
}
