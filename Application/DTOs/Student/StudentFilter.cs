using Application.Common;

namespace Application.DTOs.Student;

public class StudentFilter : PagedFilter
{
    public string? Search { get; set; }
    public bool? IsActive { get; set; }
}