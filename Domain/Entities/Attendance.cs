using Domain.Common;
using Domain.Enums;

namespace Domain.Entities;

public class Attendance : BaseEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public int GroupId { get; set; }
    public Groups Group { get; set; } = null!;

    public DateOnly LessonDate { get; set; }
    public AttendanceStatus Status { get; set; }
}
