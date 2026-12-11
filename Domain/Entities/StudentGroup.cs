using Domain.Common;

namespace Domain.Entities;

public class StudentGroup : BaseEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public int GroupId { get; set; }
    public Groups Group { get; set; } = null!;

    public DateTime JoinedAt { get; set; }
    public bool IsActive { get; set; } = true;
}
