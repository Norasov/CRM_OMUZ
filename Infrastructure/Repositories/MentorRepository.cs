using Application.DTOs.Mentor;
using Application.Interfaces;
using Domain.Constants;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class MentorRepository(AppDbContext context) : IMentorRepository
{
    private readonly AppDbContext _context = context;

    public async Task<(List<Mentor> Items, int TotalRecords)> GetPagedAsync(MentorFilter filter)
    {
        var query = _context.Mentors.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToLower();
            query = query.Where(m => m.FullName.ToLower().Contains(search)
                                  || m.Phone.Contains(search)
                                  || m.Specialization.ToLower().Contains(search));
        }

        var total = await query.CountAsync();
        var items = await query
            .Include(m => m.Groups)
            .OrderBy(m => m.Id)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return (items, total);
    }

    public Task<Mentor?> GetByIdAsync(int id) =>
        _context.Mentors
            .AsNoTracking()
            .Include(m => m.Groups)
            .ThenInclude(g => g.StudentGroups)
            .FirstOrDefaultAsync(m => m.Id == id);

    public Task<List<Mentor>> GetByCourseAsync(int courseId) =>
        _context.Mentors
            .AsNoTracking()
            .Include(m => m.Groups)
            .Where(m => m.Groups.Any(g => g.CourseId == courseId))
            .OrderBy(m => m.FullName)
            .ToListAsync();

    public async Task<Mentor> AddAsync(Mentor mentor)
    {
        _context.Mentors.Add(mentor);
        await _context.SaveChangesAsync();
        return mentor;
    }

    public async Task UpdateAsync(Mentor mentor)
    {
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Mentor mentor)
    {
        _context.Mentors.Remove(mentor);
        await _context.SaveChangesAsync();
    }

    public Task<bool> HasActiveGroupsAsync(int mentorId) =>
        _context.Groups.AnyAsync(g => g.MentorId == mentorId && g.Status == GroupStatus.Active);

    public Task<Mentor?> FindEntityByIdAsync(int id) =>
        _context.Mentors
            .Include(m => m.Groups)
            .FirstOrDefaultAsync(m => m.Id == id);

    public Task<Mentor?> GetByUserIdAsync(int userId) =>
        _context.Mentors.AsNoTracking().FirstOrDefaultAsync(m => m.UserId == userId);

    public Task<bool> IsMentorUserAsync(int userId) =>
        _context.UserRoles.AnyAsync(ur => ur.UserId == userId
            && _context.Roles.Any(r => r.Id == ur.RoleId && r.Name == Roles.Mentor));

    public Task<bool> UserIdTakenAsync(int userId, int? excludeMentorId = null) =>
        _context.Mentors.AnyAsync(m => m.UserId == userId
            && (!excludeMentorId.HasValue || m.Id != excludeMentorId.Value));
}
