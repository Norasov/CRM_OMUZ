using Application.DTOs.StudentGroup;
using FluentValidation;

namespace Application.Validators.StudentGroup;

public class AddStudentGroupValidator : AbstractValidator<AddStudentGroupDto>
{
    public AddStudentGroupValidator()
    {
        RuleFor(x => x.StudentId).GreaterThan(0).WithMessage("StudentId нодуруст аст");
        RuleFor(x => x.GroupId).GreaterThan(0).WithMessage("GroupId нодуруст аст");
    }
}
