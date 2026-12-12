using Application.DTOs.Lead;
using FluentValidation;

namespace Application.Validators.Lead;

public class UpdateLeadValidator : AbstractValidator<UpdateLeadDto>
{
    public UpdateLeadValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Номро ворид кунед")
            .MaximumLength(100).WithMessage("Ном то 100 ҳарф");
        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Телефонро ворид кунед")
            .MaximumLength(20).WithMessage("Телефон то 20 аломат");
        RuleFor(x => x.Source)
            .IsInEnum().WithMessage("Манбаъ нодуруст аст");
        RuleFor(x => x.Comment)
            .MaximumLength(500).WithMessage("Шарҳ то 500 аломат");
        RuleFor(x => x.CourseId)
            .GreaterThan(0).When(x => x.CourseId.HasValue)
            .WithMessage("CourseId нодуруст аст");
    }
}