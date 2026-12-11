using Application.Common;
using Application.DTOs.Users;

namespace Application.Interfaces;

public interface IUserService
{
    Task<PagedResponse<UserDto>> GetAllAsync(UserFilter filter);
    Task<GenericResponse<UserDto>> GetByIdAsync(int id);
    Task<GenericResponse<UserDto>> SetActiveAsync(int id, bool isActive, int currentUserId);
}
