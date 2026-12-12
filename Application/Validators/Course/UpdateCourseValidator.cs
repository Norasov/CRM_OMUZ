using Application.DTOs.Course;
using FluentValidation;

namespace Application.Validators.Course;

public class UpdateCourseValidator : AbstractValidator<UpdateCourseDto>
{
    public UpdateCourseValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Номи курсро ворид кунед")
            .MaximumLength(100).WithMessage("Ном то 100 ҳарф");
        RuleFor(x => x.Description).MaximumLength(1000).WithMessage("Тавсиф то 1000 аломат");
        RuleFor(x => x.Price).GreaterThan(0).WithMessage("Нарх бояд аз 0 зиёд бошад");
        RuleFor(x => x.DurationMonths).GreaterThan(0).WithMessage("Давомнокӣ бояд аз 0 зиёд бошад");
    }
}
