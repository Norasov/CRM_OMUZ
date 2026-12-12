using Application.Common;
using Domain.Enums;

namespace Application.DTOs.Lead;

public class LeadFilter : PagedFilter
{
    public LeadStatus? Status { get; set; }
}