using Application.DTOs.Group;
using FluentValidation;
using Domain.Enums;

namespace Application.Validators.Group;

public class CreateGroupDtoValidators : AbstractValidator<CreateGroupDto>
{
    public CreateGroupDtoValidators()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Номи гурӯҳ ҳатмист.")
        .MaximumLength(150).WithMessage("Номи гурӯҳ набояд аз 150 аломат зиёд бошад.");

        RuleFor(x => x.CourseId)
        .GreaterThan(0).WithMessage("CourseId нодуруст аст.");

        RuleFor(x => x.MentorId).GreaterThan(0).WithMessage("MentorId нодуруст аст.");

        RuleFor(x => x.LessonDays).NotEqual(WeekDays.None).WithMessage("Ҳадди ақал як рӯзи дарс бояд интихоб шавад.");

        RuleFor(x => x.StartTime).LessThan(x => x.EndTime).WithMessage("Вақти оғоз бояд аз вақти анҷом пештар бошад.");

        RuleFor(x => x.Room).NotEmpty().WithMessage("Утоқ (Room) ҳатмист.")
        .MaximumLength(50).WithMessage("Номи утоқ набояд аз 50 аломат зиёд бошад.");

        RuleFor(x => x.EndDate).GreaterThanOrEqualTo(x => x.StartDate)
        .When(x => x.EndDate.HasValue).WithMessage("Санаи анҷом набояд аз санаи оғоз пештар бошад.");

        RuleFor(x => x.MaxStudents)
        .GreaterThan(0).WithMessage("Ҳадди аксари донишҷӯён бояд аз 0 зиёд бошад.");
    }
}
