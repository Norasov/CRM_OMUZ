using Application.DTOs.Attendance;
using FluentValidation;

namespace Application.Validators.Attendance;

public class CreateGroupAttendanceValidator : AbstractValidator<CreateGroupAttendanceDto>
{
    public CreateGroupAttendanceValidator()
    {
        RuleFor(x => x.GroupId)
            .GreaterThan(0).WithMessage("Гурӯҳро интихоб кунед");

        RuleFor(x => x.LessonDate)
            .NotEmpty().WithMessage("Санаи дарсро ворид кунед");

        RuleFor(x => x.Students)
            .NotEmpty().WithMessage("Рӯйхати донишҷӯён холӣ аст");

        RuleFor(x => x.Students)
            .Must(list => list.Select(s => s.StudentId).Distinct().Count() == list.Count)
            .WithMessage("Донишҷӯ дар рӯйхат ду бор такрор шудааст");

        RuleForEach(x => x.Students).ChildRules(student =>
        {
            student.RuleFor(s => s.StudentId)
                .GreaterThan(0).WithMessage("StudentId нодуруст аст");
            student.RuleFor(s => s.Status)
                .IsInEnum().WithMessage("Статуси давомот нодуруст аст (Present, Absent, Late)");
        });
    }
}
