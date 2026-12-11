using Application.Common;
using Application.DTOs.StudentGroup;

namespace Application.Interfaces;

public interface IStudentGroupService
{
    Task<GenericResponse<List<GetStudentGroupDto>>> GetByGroupIdAsync(int groupId);
    Task<GenericResponse<List<GetStudentGroupDto>>> GetByStudentIdAsync(int studentId);
    Task<GenericResponse<GetStudentGroupDto>> AddAsync(AddStudentGroupDto dto);
    Task<GenericResponse<bool>> DeleteAsync(int id);
}
