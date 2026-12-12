using Domain.Enums;

namespace Application.DTOs.Attendance;

public class UpdateAttendanceDto
{
    public AttendanceStatus Status { get; set; }
}
