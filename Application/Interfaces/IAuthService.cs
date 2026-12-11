using Application.Common;
using Application.DTOs.Auth;
using Application.DTOs.Users;

namespace Application.Interfaces;

public interface IAuthService
{
    Task<GenericResponse<LoginResponse>> LoginAsync(LoginDto dto);
    Task<GenericResponse<UserDto>> RegisterAsync(RegisterDto dto);
    Task<GenericResponse<string>> ForgotPasswordAsync(ForgotPasswordDto dto);
    Task<GenericResponse<string>> ResetPasswordAsync(ResetPasswordDto dto);
    Task<GenericResponse<string>> ChangePasswordAsync(int userId, ChangePasswordDto dto);
}
