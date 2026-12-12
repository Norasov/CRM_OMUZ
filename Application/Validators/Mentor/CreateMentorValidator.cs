using Application.DTOs.Mentor;
using FluentValidation;

namespace Application.Validators.Mentor;

public class CreateMentorValidator : AbstractValidator<CreateMentorDto>
{
    public CreateMentorValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Номи устодро ворид кунед")
            .MaximumLength(100).WithMessage("Ном то 100 ҳарф");
        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Телефонро ворид кунед")
            .MaximumLength(20).WithMessage("Телефон то 20 аломат");
        RuleFor(x => x.Specialization)
            .NotEmpty().WithMessage("Ихтисосро ворид кунед")
            .MaximumLength(100).WithMessage("Ихтисос то 100 ҳарф");
        RuleFor(x => x.Salary)
            .GreaterThan(0).WithMessage("Маош бояд аз 0 зиёд бошад");
        RuleFor(x => x.UserId)
            .GreaterThan(0).When(x => x.UserId.HasValue).WithMessage("UserId нодуруст аст");
    }
}
