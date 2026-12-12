namespace Application.DTOs.Student;

public class StudentProfileDto : GetStudentDto
{
    public List<StudentProfileGroupDto> Groups { get; set; } = new();
    public List<StudentProfilePaymentDto> Payments { get; set; } = new();
    public List<StudentProfileAttendanceDto> Attendances { get; set; } = new();
}