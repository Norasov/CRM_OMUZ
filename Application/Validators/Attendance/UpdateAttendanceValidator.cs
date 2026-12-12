using Application.DTOs.Attendance;
using FluentValidation;

namespace Application.Validators.Attendance;

public class UpdateAttendanceValidator : AbstractValidator<UpdateAttendanceDto>
{
    public UpdateAttendanceValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Статуси давомот нодуруст аст (Present, Absent, Late)");
    }
}
