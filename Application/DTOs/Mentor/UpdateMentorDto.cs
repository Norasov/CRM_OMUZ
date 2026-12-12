namespace Application.DTOs.Mentor;

public class UpdateMentorDto
{
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public int? UserId { get; set; }
}
