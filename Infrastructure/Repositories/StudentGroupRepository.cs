using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class StudentGroupRepository(
    AppDbContext appDbContext) : IStudentGroupRepository
{
    private readonly AppDbContext dbContext = appDbContext;

    public async Task<bool> AddAsync(StudentGroup studentGroup)
    {
        dbContext.StudentGroups.Add(studentGroup);
        return await dbContext.SaveChangesAsync() > 0;
    }

    public async Task<int> GetActiveCountByGroupIdAsync(int groupId)
    {
        return await dbContext.StudentGroups.AsNoTracking()
        .CountAsync(s => s.GroupId == groupId && s.IsActive);
    }

    public async Task<List<StudentGroup>> GetByGroupIdAsync(int groupId)
    {
        return await dbContext.StudentGroups.AsNoTracking().Where(s => s.GroupId == groupId)
        .Include(s => s.Student).Include(s => s.Group).ToListAsync();
    }

    public async Task<StudentGroup?> GetByIdAsync(int id)
    {
        return await dbContext.StudentGroups.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<StudentGroup?> GetByStudentAndGroupAsync(int studentId, int groupId)
    {
        return await dbContext.StudentGroups.FirstOrDefaultAsync(s => s.StudentId == studentId && s.GroupId == groupId);
    }

    public async Task<List<StudentGroup>> GetByStudentIdAsync(int studentId)
    {
        return await dbContext.StudentGroups.AsNoTracking().Where(s => s.StudentId == studentId)
        .Include(s => s.Group).Include(s => s.Student).ToListAsync();
    }

    public async Task<Groups?> GetGroupByIdAsync(int groupId)
    {
        return await dbContext.Groups.AsNoTracking()
        .FirstOrDefaultAsync(s => s.Id == groupId && s.Status != GroupStatus.Finished);
    }

    public Task SaveChangesAsync()
    {
        return dbContext.SaveChangesAsync();
    }


    public async Task<bool> StudentExistsAsync(int studentId)
    {
        return await dbContext.Students.AsNoTracking()
        .AnyAsync(s => s.Id == studentId);
    }

    public async Task<bool> UpdateAsync(StudentGroup studentGroup)
    {
        dbContext.StudentGroups.Update(studentGroup);
        return await dbContext.SaveChangesAsync() > 0;
    }

}
