using Application.DTOs.Course;
using Application.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CourseRepository(AppDbContext context) : ICourseRepository
{
    private readonly AppDbContext _context = context;

    public async Task<(List<GetCourseDto> Items, int TotalRecords)> GetPagedAsync(CourseFilter filter)
    {
        var query = _context.Courses.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToLower();
            query = query.Where(x => x.Name.ToLower().Contains(search));
        }
        if (filter.IsActive.HasValue)
            query = query.Where(x => x.IsActive == filter.IsActive.Value);

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(x => x.Id)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(x => new GetCourseDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                Price = x.Price,
                DurationMonths = x.DurationMonths,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .ToListAsync();

        return (items, total);
    }

    public Task<GetCourseDto?> GetByIdAsync(int id) =>
        _context.Courses.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new GetCourseDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                Price = x.Price,
                DurationMonths = x.DurationMonths,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .FirstOrDefaultAsync();

    public Task<Domain.Entities.Course?> FindEntityByIdAsync(int id) =>
        _context.Courses.FirstOrDefaultAsync(x => x.Id == id);

    public Task<bool> NameExistsAsync(string name, int? excludeId = null)
    {
        var normalized = name.Trim().ToLower();
        var query = _context.Courses.Where(x => x.Name.ToLower() == normalized);
        if (excludeId.HasValue)
            query = query.Where(x => x.Id != excludeId.Value);
        return query.AnyAsync();
    }

    public Task<bool> HasGroupsAsync(int courseId) =>
        _context.Groups.AsNoTracking().AnyAsync(x => x.CourseId == courseId);

    public async Task<Domain.Entities.Course> AddAsync(Domain.Entities.Course course)
    {
        _context.Courses.Add(course);
        await _context.SaveChangesAsync();
        return course;
    }

    public async Task UpdateAsync(Domain.Entities.Course course)
    {
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Domain.Entities.Course course)
    {
        _context.Courses.Remove(course);
        await _context.SaveChangesAsync();
    }
}
