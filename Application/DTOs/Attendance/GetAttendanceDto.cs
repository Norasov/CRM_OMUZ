using Domain.Enums;

namespace Application.DTOs.Attendance;

public class GetAttendanceDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public DateOnly LessonDate { get; set; }
    public AttendanceStatus Status { get; set; }
}
