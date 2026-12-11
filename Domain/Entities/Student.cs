using Domain.Common;

namespace Domain.Entities;

public class Student : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateOnly? BirthDate { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;

    public int? UserId { get; set; }
    public AppUser? User { get; set; }

    public List<StudentGroup> StudentGroups { get; set; } = new();
    public List<Payment> Payments { get; set; } = new();
    public List<Attendance> Attendances { get; set; } = new();
}
