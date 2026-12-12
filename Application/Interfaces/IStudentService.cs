using Application.Common;
using Application.DTOs.Student;

namespace Application.Interfaces;

public interface IStudentService
{
    Task<GenericResponse<GetStudentDto>> AddStudentAsync(CreateStudentDto dto);
    Task<GenericResponse<GetStudentDto>> UpdateStudentAsync(int id, UpdateStudentDto dto);
    Task<GenericResponse<bool>> DeleteStudentAsync(int id);
    Task<GenericResponse<GetStudentDto>> ActivateStudentAsync(int id);
    Task<GenericResponse<GetStudentDto>> GetStudentAsync(int id);
    Task<GenericResponse<StudentProfileDto>> GetStudentProfileAsync(int id);
    Task<PagedResponse<GetStudentDto>> GetStudentsAsync(StudentFilter filter);
}