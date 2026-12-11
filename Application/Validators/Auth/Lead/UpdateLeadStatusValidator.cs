using Application.DTOs.Lead;
using FluentValidation;

namespace Application.Validators.Lead;

public class UpdateLeadStatusValidator : AbstractValidator<UpdateLeadStatusDto>
{
    public UpdateLeadStatusValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Статус нодуруст аст");
    }
}