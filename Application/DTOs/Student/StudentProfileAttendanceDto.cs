using Domain.Enums;

namespace Application.DTOs.Student;

public class StudentProfileAttendanceDto
{
    public int GroupId { get; set; }
    public DateOnly LessonDate { get; set; }
    public AttendanceStatus Status { get; set; }
}