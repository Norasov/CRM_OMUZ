using Domain.Enums;

namespace Application.DTOs.Lead;

public class UpdateLeadStatusDto
{
    public LeadStatus Status { get; set; }
}