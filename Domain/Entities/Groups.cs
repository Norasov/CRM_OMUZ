using Domain.Common;
using Domain.Enums;

namespace Domain.Entities;

public class Groups : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public int MentorId { get; set; }
    public Mentor Mentor { get; set; } = null!;

    public WeekDays LessonDays { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public string Room { get; set; } = string.Empty;

    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public GroupStatus Status { get; set; } = GroupStatus.Waiting;
    public int MaxStudents { get; set; } = 15;

    public List<StudentGroup> StudentGroupss { get; set; } = new();
}
