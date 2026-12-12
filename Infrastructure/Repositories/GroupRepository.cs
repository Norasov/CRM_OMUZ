using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class GroupRepository(AppDbContext appDbContext) : IGroupRepository
{
    private readonly AppDbContext dbContext = appDbContext;

    public async Task<List<Group>> GetAllAsync(GroupStatus? status = null)
    {
        var query = dbContext.Groups.AsNoTracking();

        if (status.HasValue)
        {
            query = query.Where(g => g.Status == status.Value);
        }

        return await query.OrderBy(g => g.Id).ToListAsync();
    }

    public async Task<Group?> GetByIdAsync(int id)
    {
        return await dbContext.Groups.FirstOrDefaultAsync(g => g.Id == id);
    }

    public async Task<List<Group>> GetByCourseIdAsync(int courseId)
    {
        return await dbContext.Groups.AsNoTracking()
        .Where(g => g.CourseId == courseId)
        .OrderBy(g => g.Id).ToListAsync();
    }

    public async Task<List<Group>> GetByMentorIdAsync(int mentorId)
    {
        return await dbContext.Groups.AsNoTracking()
        .Where(g => g.MentorId == mentorId)
        .OrderBy(g => g.Id).ToListAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await dbContext.Groups
        .AnyAsync(g => g.Id == id);
    }

    public async Task<bool> CourseExistsAsync(int courseId)
    {
        return await dbContext.Courses.AsNoTracking()
        .AnyAsync(c => c.Id == courseId);
    }

    public async Task<bool> MentorExistsAsync(int mentorId)
    {
        return await dbContext.Mentors.AsNoTracking()
        .AnyAsync(m => m.Id == mentorId);
    }

    public async Task<bool> HasConflictAsync(
    string room, int mentorId, WeekDays lessonDays,
    TimeOnly startTime, TimeOnly endTime, int? excludeGroupId = null)
    {
        var normalizedRoom = room.Trim();

        var activeGroups = await dbContext.Groups.AsNoTracking()
        .Where(g => g.Status == GroupStatus.Active)
        .Where(g => excludeGroupId == null || g.Id != excludeGroupId.Value)
        .Where(g => g.Room == normalizedRoom || g.MentorId == mentorId).ToListAsync();

        return activeGroups.Any(g =>
        (g.LessonDays & lessonDays) != WeekDays.None &&
        startTime < g.EndTime && endTime > g.StartTime);
    }

    public async Task<bool> AddAsync(Group group)
    {
        await dbContext.Groups.AddAsync(group);
        return await dbContext.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateAsync(Group group)
    {
        dbContext.Groups.Update(group);
        return await dbContext.SaveChangesAsync() > 0;
    }

    public async Task SaveChangesAsync()
    {
        await dbContext.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(Group group)
    {
        dbContext.Groups.Remove(group);
        return await dbContext.SaveChangesAsync() > 0;
    }
}
