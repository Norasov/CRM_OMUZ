namespace Application.DTOs.Attendance;

public class CreateGroupAttendanceDto
{
    public int GroupId { get; set; }
    public DateOnly LessonDate { get; set; }
    public List<StudentAttendanceItemDto> Students { get; set; } = new();
}
