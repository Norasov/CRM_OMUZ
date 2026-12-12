using Application.Common;
using Application.DTOs.Course;

namespace Application.Interfaces;

public interface ICourseService
{
    Task<PagedResponse<GetCourseDto>> GetAllAsync(CourseFilter filter);
    Task<GenericResponse<GetCourseDto>> GetByIdAsync(int id);
    Task<GenericResponse<GetCourseDto>> CreateAsync(CreateCourseDto dto);
    Task<GenericResponse<GetCourseDto>> UpdateAsync(int id, UpdateCourseDto dto);
    Task<GenericResponse<GetCourseDto>> SetActiveAsync(int id, bool isActive);
    Task<GenericResponse<bool>> DeleteAsync(int id);
}
