using Application.DTOs.StudentGroup;
using FluentValidation;

namespace Application.Validators.Auth;

public class AddStudentGroupValidator : AbstractValidator<AddStudentGroupDto>
{
    public AddStudentGroupValidator()
    {
        RuleFor(x => x.StudentId).GreaterThan(0).WithMessage("Выбирете Студента ");
        RuleFor(x => x.GroupId).GreaterThan(0).WithMessage("Выбирете Группу ");
    }
}
