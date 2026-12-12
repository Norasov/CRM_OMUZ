using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AttendanceRepository(AppDbContext context) : IAttendanceRepository
{
    private readonly AppDbContext _context = context;

    public Task<Group?> GetGroupAsync(int groupId) =>
        _context.Groups.AsNoTracking().FirstOrDefaultAsync(g => g.Id == groupId);

    public Task<Student?> GetStudentAsync(int studentId) =>
        _context.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == studentId);

    public Task<List<int>> GetActiveStudentIdsAsync(int groupId) =>
        _context.StudentGroups
            .AsNoTracking()
            .Where(sg => sg.GroupId == groupId && sg.IsActive)
            .Select(sg => sg.StudentId)
            .ToListAsync();

    public Task<List<Attendance>> GetByGroupAsync(int groupId, DateOnly? date)
    {
        var query = _context.Attendances
            .AsNoTracking()
            .Include(a => a.Student)
            .Include(a => a.Group)
            .Where(a => a.GroupId == groupId);

        if (date.HasValue)
            query = query.Where(a => a.LessonDate == date.Value);

        return query
            .OrderByDescending(a => a.LessonDate)
            .ThenBy(a => a.Student.FullName)
            .ToListAsync();
    }

    public Task<List<Attendance>> GetByStudentAsync(int studentId) =>
        _context.Attendances
            .AsNoTracking()
            .Include(a => a.Student)
            .Include(a => a.Group)
            .Where(a => a.StudentId == studentId)
            .OrderByDescending(a => a.LessonDate)
            .ToListAsync();

    // Бе AsNoTracking, чунки Status-ро иваз мекунем
    public Task<Attendance?> FindEntityByIdAsync(int id) =>
        _context.Attendances
            .Include(a => a.Student)
            .Include(a => a.Group)
            .FirstOrDefaultAsync(a => a.Id == id);

    public Task<List<Attendance>> FindEntitiesAsync(int groupId, DateOnly date) =>
        _context.Attendances
            .Where(a => a.GroupId == groupId && a.LessonDate == date)
            .ToListAsync();

    public void AddRange(List<Attendance> items) =>
        _context.Attendances.AddRange(items);

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public Task<List<Attendance>> GetByGroupAndDateWithNamesAsync(int groupId, DateOnly date, List<int> studentIds) =>
        _context.Attendances
            .AsNoTracking()
            .Include(a => a.Student)
            .Include(a => a.Group)
            .Where(a => a.GroupId == groupId && a.LessonDate == date && studentIds.Contains(a.StudentId))
            .OrderBy(a => a.Student.FullName)
            .ToListAsync();
}
