using Application.DTOs.Users;
using Application.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserRepository(AppDbContext context) : IUserRepository
{
    private readonly AppDbContext _context = context;

    public async Task<(List<UserDto> Items, int TotalRecords)> GetPagedAsync(UserFilter filter)
    {
        var query = UsersWithRole();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToLower();
            query = query.Where(u => u.FullName.ToLower().Contains(search)
                                  || u.UserName.ToLower().Contains(search)
                                  || u.Email.ToLower().Contains(search));
        }
        if (!string.IsNullOrWhiteSpace(filter.Role))
            query = query.Where(u => u.Role == filter.Role);
        if (filter.IsActive.HasValue)
            query = query.Where(u => u.IsActive == filter.IsActive.Value);

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(u => u.Id)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return (items, total);
    }

    public Task<UserDto?> GetByIdAsync(int id) =>
        UsersWithRole().FirstOrDefaultAsync(u => u.Id == id);

    private IQueryable<UserDto> UsersWithRole() =>
        _context.Users
            .AsNoTracking()
            .Select(u => new UserDto
            {
                Id = u.Id,
                FullName = u.FullName,
                UserName = u.UserName!,
                Email = u.Email!,
                PhoneNumber = u.PhoneNumber,
                Role = _context.UserRoles
                    .Where(ur => ur.UserId == u.Id)
                    .Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name!)
                    .FirstOrDefault() ?? "",
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt
            });
}
