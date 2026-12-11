using Application.DTOs.Payment;
using FluentValidation;

namespace Application.Validators.Payment;

public class CreatePaymentValidator : AbstractValidator<CreatePaymentDto>
{
    public CreatePaymentValidator()
    {
        RuleFor(x => x.StudentId).GreaterThan(0);
        RuleFor(x => x.GroupId).GreaterThan(0);
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.ForMonth)
            .Matches(@"^\d{4}-\d{2}$").WithMessage("Формати моҳи пардохт бояд yyyy-MM бошад")
            .Must(BeValidMonth).WithMessage("Моҳи пардохт нодуруст аст");
        RuleFor(x => x.Comment).MaximumLength(500);
    }

    private static bool BeValidMonth(string month)
    {
        if (month.Length != 7 || month[4] != '-') return false;
        return int.TryParse(month.Substring(0, 4), out _) &&
               int.TryParse(month.Substring(5, 2), out var mon) &&
               mon is >= 1 and <= 12;
    }
}
