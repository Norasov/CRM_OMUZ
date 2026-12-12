using Application.Common;
using Application.DTOs.Group;
using Domain.Enums;

namespace Application.Interfaces;

public interface IGroupService
{
    Task<GenericResponse<List<GetGroupDto>>> GetAllAsync(GroupStatus? status = null);
    Task<GenericResponse<GetGroupDto>> GetByIdAsync(int id);
    Task<GenericResponse<List<GetGroupDto>>> GetByCourseIdAsync(int courseId);
    Task<GenericResponse<List<GetGroupDto>>> GetByMentorIdAsync(int mentorId);
    Task<GenericResponse<List<GetGroupDto>>> GetScheduleAsync();
    Task<GenericResponse<GetGroupDto>> CreateAsync(CreateGroupDto dto);
    Task<GenericResponse<GetGroupDto>> UpdateAsync(int id, UpdateGroupDto dto);
    Task<GenericResponse<GetGroupDto>> ChangeStatusAsync(int id, GroupStatus newStatus);
    Task<GenericResponse<bool>> DeleteAsync(int id);
}
