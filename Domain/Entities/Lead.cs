using Domain.Common;
using Domain.Enums;

namespace Domain.Entities;

public class Lead : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public LeadSource Source { get; set; }
    public LeadStatus Status { get; set; } = LeadStatus.New;
    public string? Comment { get; set; }

    public int? CourseId { get; set; }
    public Course? Course { get; set; }

    public int? StudentId { get; set; }
    public Student? Student { get; set; }
}
