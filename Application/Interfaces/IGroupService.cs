using Application.Common;
using Application.DTOs.Group;
using Domain.Enums;

namespace Application.Interfaces;

public interface IGroupService
{
    Task<GenericResponse<List<GetGroupDto>>> GetAllAsync(GroupStatus? status = null, int? mentorUserId = null);
    Task<GenericResponse<GetGroupDto>> GetByIdAsync(int id, int? mentorUserId = null);
    Task<GenericResponse<List<GetGroupDto>>> GetByCourseIdAsync(int courseId, int? mentorUserId = null);
    Task<GenericResponse<List<GetGroupDto>>> GetByMentorIdAsync(int mentorId, int? mentorUserId = null);
    Task<GenericResponse<List<GetGroupDto>>> GetScheduleAsync(int? mentorUserId = null);
    Task<GenericResponse<GetGroupDto>> CreateAsync(CreateGroupDto dto);
    Task<GenericResponse<GetGroupDto>> UpdateAsync(int id, UpdateGroupDto dto);
    Task<GenericResponse<GetGroupDto>> ChangeStatusAsync(int id, GroupStatus newStatus);
    Task<GenericResponse<bool>> DeleteAsync(int id);
}