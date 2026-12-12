using Application.DTOs.Student;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class StudentRepository(AppDbContext appDbContext) : IStudentRepository
{
    private readonly AppDbContext _context = appDbContext;

    public async Task<bool> AddStudentAsync(Student student)
    {
        _context.Students.Add(student);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> UpdateStudentAsync(Student student)
    {
        _context.Students.Update(student);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeleteStudentAsync(int id)
    {
        var student = await _context.Students.FirstOrDefaultAsync(x => x.Id == id);
        if (student == null)
        {
            return false;
        }

        student.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<Student?> GetStudentAsync(int id)
    {
        return await _context.Students.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Student?> GetStudentProfileAsync(int id)
    {
        return await _context.Students
            .AsNoTracking()
            .Include(x => x.StudentGroups).ThenInclude(sg => sg.Group).ThenInclude(g => g.Course)
            .Include(x => x.Payments)
            .Include(x => x.Attendances)
            .AsSplitQuery()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<(List<Student> Students, int TotalRecords)> GetStudentsAsync(StudentFilter filter)
    {
        var students = _context.Students.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToLower();
            students = students.Where(x => x.FullName.ToLower().Contains(search) || x.Phone.Contains(search));
        }
        if (filter.IsActive.HasValue)
        {
            students = students.Where(x => x.IsActive == filter.IsActive.Value);
        }

        var totalRecords = await students.CountAsync();

        var pageStudents = await students
            .OrderBy(x => x.Id)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return (pageStudents, totalRecords);
    }
    public async Task<bool> PhoneExistsAsync(string phone, int? exceptId = null)
    {
        var students = _context.Students.Where(x => x.Phone == phone);

        if (exceptId.HasValue)
        {
            students = students.Where(x => x.Id != exceptId.Value);
        }

        return await students.AnyAsync();
    }

    public async Task<bool> HasActiveGroupsAsync(int studentId)
    {
        return await _context.StudentGroups.AnyAsync(x => x.StudentId == studentId && x.IsActive);
    }

}