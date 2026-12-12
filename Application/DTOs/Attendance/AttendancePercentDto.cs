namespace Application.DTOs.Attendance;

public class AttendancePercentDto
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int TotalLessons { get; set; }
    public int Present { get; set; }
    public int Absent { get; set; }
    public int Late { get; set; }
    public double Percent { get; set; }
}
