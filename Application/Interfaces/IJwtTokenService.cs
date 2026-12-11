using Application.DTOs.Auth;
using Domain.Entities;

namespace Application.Interfaces;

public interface IJwtTokenService
{
    LoginResponse GenerateToken(AppUser user, IList<string> roles);
}
