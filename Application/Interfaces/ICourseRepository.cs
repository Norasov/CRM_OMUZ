using Application.DTOs.Course;
using Domain.Entities;

namespace Application.Interfaces;

public interface ICourseRepository
{
    Task<(List<GetCourseDto> Items, int TotalRecords)> GetPagedAsync(CourseFilter filter);
    Task<GetCourseDto?> GetByIdAsync(int id);
    Task<Course?> FindEntityByIdAsync(int id);
    Task<bool> NameExistsAsync(string name, int? excludeId = null);
    Task<bool> HasGroupsAsync(int courseId);
    Task<Course> AddAsync(Course course);
    Task UpdateAsync(Course course);
    Task DeleteAsync(Course course);
}
