using Application.Common;

namespace Application.DTOs.Users;

public class UserFilter : PagedFilter
{
    public string? Search { get; set; }
    public string? Role { get; set; }
    public bool? IsActive { get; set; }
}
