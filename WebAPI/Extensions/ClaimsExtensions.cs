using System.Security.Claims;

namespace WebAPI.Extensions;

public static class ClaimsExtensions
{
    public static int GetUserId(this ClaimsPrincipal user) =>
        int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public static string GetRole(this ClaimsPrincipal user) =>
        user.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

    public static string GetFullName(this ClaimsPrincipal user) =>
        user.FindFirstValue("fullName") ?? string.Empty;
}
