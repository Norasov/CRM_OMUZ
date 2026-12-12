using Domain.Enums;

namespace Application.DTOs.Lead;

public class CreateLeadDto
{
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public LeadSource Source { get; set; }
    public string? Comment { get; set; }
    public int? CourseId { get; set; }
}