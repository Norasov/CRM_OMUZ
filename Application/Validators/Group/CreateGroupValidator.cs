using Application.DTOs.Group;
using Domain.Enums;
using FluentValidation;

namespace Application.Validators.Group;

public class CreateGroupValidator : AbstractValidator<CreateGroupDto>
{
    public CreateGroupValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Номи гурӯҳро ворид кунед")
            .MaximumLength(100).WithMessage("Ном то 100 аломат");
        RuleFor(x => x.CourseId).GreaterThan(0).WithMessage("Курсро интихоб кунед");
        RuleFor(x => x.MentorId).GreaterThan(0).WithMessage("Устодро интихоб кунед");
        RuleFor(x => x.LessonDays)
            .NotEqual(WeekDays.None).WithMessage("Ҳадди ақал як рӯзи дарсро интихоб кунед");
        RuleFor(x => x.StartTime)
            .LessThan(x => x.EndTime).WithMessage("Вақти оғоз бояд аз вақти анҷом пештар бошад");
        RuleFor(x => x.Room)
            .NotEmpty().WithMessage("Утоқро ворид кунед")
            .MaximumLength(50).WithMessage("Утоқ то 50 аломат");
        RuleFor(x => x.StartDate).NotEmpty().WithMessage("Санаи оғозро ворид кунед");
        RuleFor(x => x.EndDate)
            .GreaterThanOrEqualTo(x => x.StartDate).When(x => x.EndDate.HasValue)
            .WithMessage("Санаи анҷом набояд аз санаи оғоз пештар бошад");
        RuleFor(x => x.MaxStudents)
            .InclusiveBetween(1, 100).WithMessage("Шумораи донишҷӯён аз 1 то 100");
        RuleFor(x => x.Status)
            .Must(s => s is GroupStatus.Waiting or GroupStatus.Active)
            .WithMessage("Гурӯҳи нав танҳо Waiting ё Active шуда метавонад");
    }
}
