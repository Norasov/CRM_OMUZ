using Application.Common;

namespace Application.DTOs.Mentor;

public class MentorFilter : PagedFilter
{
    public string? Search { get; set; }
}
