using Domain.Enums;

namespace Application.DTOs.Lead;

public class GetLeadDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public LeadSource Source { get; set; }
    public LeadStatus Status { get; set; }
    public string? Comment { get; set; }
    public int? CourseId { get; set; }
    public int? StudentId { get; set; }
    public DateTime CreatedAt { get; set; }
}