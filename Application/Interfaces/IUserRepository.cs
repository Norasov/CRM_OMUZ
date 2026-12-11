using Application.DTOs.Users;

namespace Application.Interfaces;

public interface IUserRepository
{
    Task<(List<UserDto> Items, int TotalRecords)> GetPagedAsync(UserFilter filter);
    Task<UserDto?> GetByIdAsync(int id);
}
