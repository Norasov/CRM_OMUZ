using Application.Common;

namespace Application.DTOs.Course;

public class CourseFilter : PagedFilter
{
    public string? Search { get; set; }
    public bool? IsActive { get; set; }
}
