namespace Application.DTOs.Mentor;

public class GetMentorDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public int? UserId { get; set; }
    public int GroupsCount { get; set; }
    public DateTime CreatedAt { get; set; }
}
