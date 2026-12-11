namespace Application.DTOs.Course;

public class CreateCourseDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int DurationMonths { get; set; }
    public bool IsActive { get; set; } = true;
}
