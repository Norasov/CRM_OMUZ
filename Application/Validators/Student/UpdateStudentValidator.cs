using Application.DTOs.Student;
using FluentValidation;

namespace Application.Validators.Student;

public class UpdateStudentValidator : AbstractValidator<UpdateStudentDto>
{
    public UpdateStudentValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Номро ворид кунед")
            .MaximumLength(100).WithMessage("Ном то 100 ҳарф");
        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Телефонро ворид кунед")
            .MaximumLength(20).WithMessage("Телефон то 20 аломат");
        RuleFor(x => x.Address)
            .MaximumLength(200).WithMessage("Суроға то 200 аломат");
        RuleFor(x => x.BirthDate)
            .Must(d => d == null || d.Value < DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Санаи таваллуд нодуруст аст");
    }
}