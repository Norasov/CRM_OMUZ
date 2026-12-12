namespace Application.DTOs.Mentor;

public class MentorStatisticsDto
{
    public int MentorId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public int GroupsCount { get; set; }
    public int ActiveGroupsCount { get; set; }
    public int StudentsCount { get; set; }
}
