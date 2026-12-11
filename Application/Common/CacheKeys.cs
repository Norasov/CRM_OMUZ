using Microsoft.Extensions.Caching.Memory;

namespace Application.Common;

public static class CacheKeys
{
    public static string User(int id) => $"user:{id}";

    public const string CoursesAll = "courses:all";
    public static string Course(int id) => $"course:{id}";

    public const string Dashboard = "dashboard:summary";

    public static MemoryCacheEntryOptions DefaultOptions => new()
    {
        SlidingExpiration = TimeSpan.FromMinutes(2),
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
    };

    public static MemoryCacheEntryOptions ShortOptions => new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1)
    };
}
