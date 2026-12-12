using Domain.Enums;

namespace Application.DTOs.Attendance;

public class StudentAttendanceItemDto
{
    public int StudentId { get; set; }
    public AttendanceStatus Status { get; set; }
}
