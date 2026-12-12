using Domain.Enums;

namespace Application.DTOs.Group;

public class CreateGroupDto
{
    public string Name { get; set; } = string.Empty;
    public int CourseId { get; set; }
    public int MentorId { get; set; }
    public WeekDays LessonDays { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public string Room { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public int MaxStudents { get; set; }
    public GroupStatus Status { get; set; } = GroupStatus.Waiting;
}