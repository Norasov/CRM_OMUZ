using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class GroupRepository(AppDbContext context) : IGroupRepository
{
    private readonly AppDbContext _context = context;

    public async Task<List<Group>> GetAllAsync()
    {
        return await _context.Groups
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Group?> GetByIdAsync(int id)
    {
        return await _context.Groups
            .FirstOrDefaultAsync(g => g.Id == id);
    }

    public async Task AddAsync(Group group)
    {
        await _context.Groups.AddAsync(group);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(Group group)
    {
        _context.Groups.Update(group);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(Group group)
    {
        _context.Groups.Remove(group);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> HasStudentsAsync(int groupId)
    {
        return await _context.StudentGroups
            .AnyAsync(sg => sg.GroupId == groupId);
    }

    public async Task<bool> HasPaymentsAsync(int groupId)
    {
        return await _context.Payments
            .AnyAsync(p => p.GroupId == groupId);
    }

    public async Task<bool> HasAttendanceAsync(int groupId)
    {
        return await _context.Attendances
            .AnyAsync(a => a.GroupId == groupId);
    }
}