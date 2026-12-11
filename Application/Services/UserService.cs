using Application.Common;
using Application.DTOs.Users;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class UserService(IUserRepository repository, UserManager<AppUser> userManager, IMemoryCache cache) : IUserService
{
    private readonly IUserRepository _repository = repository;
    private readonly UserManager<AppUser> _userManager = userManager;
    private readonly IMemoryCache _cache = cache;

    public async Task<PagedResponse<UserDto>> GetAllAsync(UserFilter filter)
    {
        var (items, total) = await _repository.GetPagedAsync(filter);
        return PagedResponse<UserDto>.Create(items, filter.PageNumber, filter.PageSize, total);
    }

    public async Task<GenericResponse<UserDto>> GetByIdAsync(int id)
    {
        var user = await _cache.GetOrCreateAsync(CacheKeys.User(id), async entry =>
        {
            entry.SetOptions(CacheKeys.DefaultOptions);
            return await _repository.GetByIdAsync(id);
        });

        if (user is null)
        {
            _cache.Remove(CacheKeys.User(id));
            return GenericResponse<UserDto>.Fail("Корбар ёфт нашуд", 404);
        }

        return GenericResponse<UserDto>.Ok(user);
    }

    public async Task<GenericResponse<UserDto>> SetActiveAsync(int id, bool isActive, int currentUserId)
    {
        if (id == currentUserId && !isActive)
            return GenericResponse<UserDto>.Fail("Худатонро баста наметавонед");

        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user is null)
            return GenericResponse<UserDto>.Fail("Корбар ёфт нашуд", 404);

        user.IsActive = isActive;
        await _userManager.UpdateAsync(user);

        _cache.Remove(CacheKeys.User(id));

        var dto = await _repository.GetByIdAsync(id);
        return GenericResponse<UserDto>.Ok(dto!, isActive ? "Корбар фаъол шуд" : "Корбар баста шуд");
    }
}
