using System.Text;
using Application.Common;
using Application.DTOs.Auth;
using Application.DTOs.Users;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace Application.Services;

public class AuthService(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager,
    IJwtTokenService jwt,
    IEmailQueue emailQueue,
    IOptions<AppSettings> app) : IAuthService
{
    private readonly UserManager<AppUser> _userManager = userManager;
    private readonly SignInManager<AppUser> _signInManager = signInManager;
    private readonly IJwtTokenService _jwt = jwt;
    private readonly IEmailQueue _emailQueue = emailQueue;
    private readonly AppSettings _app = app.Value;

    public async Task<GenericResponse<LoginResponse>> LoginAsync(LoginDto dto)
    {
        var login = dto.UserName.Trim();
        var user = await _userManager.FindByNameAsync(login) ?? await _userManager.FindByEmailAsync(login);
        if (user is null)
            return GenericResponse<LoginResponse>.Fail("Логин ё парол нодуруст аст", 401);

        if (!user.IsActive)
            return GenericResponse<LoginResponse>.Fail("Ҳисоби шумо баста шудааст. Ба администратор муроҷиат кунед", 403);

        var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: true);
        if (result.IsLockedOut)
            return GenericResponse<LoginResponse>.Fail("Хато бисёр шуд. Баъди 5 дақиқа боз кӯшиш кунед", 423);
        if (!result.Succeeded)
            return GenericResponse<LoginResponse>.Fail("Логин ё парол нодуруст аст", 401);

        var roles = await _userManager.GetRolesAsync(user);
        var response = _jwt.GenerateToken(user, roles);
        response.User = ToDto(user, roles.FirstOrDefault() ?? string.Empty);
        return GenericResponse<LoginResponse>.Ok(response, "Хуш омадед!");
    }

    public async Task<GenericResponse<UserDto>> RegisterAsync(RegisterDto dto)
    {
        var userName = dto.UserName.Trim().ToLower();
        var email = dto.Email.Trim().ToLower();

        if (await _userManager.FindByNameAsync(userName) is not null)
            return GenericResponse<UserDto>.Fail("Корбар бо ин логин аллакай ҳаст", 409);
        if (await _userManager.FindByEmailAsync(email) is not null)
            return GenericResponse<UserDto>.Fail("Корбар бо ин email аллакай ҳаст", 409);

        var user = new AppUser
        {
            FullName = dto.FullName.Trim(),
            UserName = userName,
            Email = email,
            PhoneNumber = dto.PhoneNumber?.Trim()
        };

        var created = await _userManager.CreateAsync(user, dto.Password);
        if (!created.Succeeded)
            return GenericResponse<UserDto>.Fail("Корбар сохта нашуд", 400, ErrorsOf(created));

        await _userManager.AddToRoleAsync(user, dto.Role);

        var (subject, body) = EmailTemplates.Welcome(user.FullName, user.UserName, dto.Role, $"{_app.FrontendUrl}/login");
        await _emailQueue.EnqueueAsync(email, subject, body);

        return GenericResponse<UserDto>.Ok(ToDto(user, dto.Role), "Корбар сохта шуд. Ба почтааш мактуб фиристода мешавад", 201);
    }

    public async Task<GenericResponse<string>> ForgotPasswordAsync(ForgotPasswordDto dto)
    {
        const string message = "Агар ин email дар система бошад, ба он линки иваз кардани парол фиристода мешавад";

        var user = await _userManager.FindByEmailAsync(dto.Email.Trim().ToLower());
        if (user is null || !user.IsActive)
            return GenericResponse<string>.Ok(string.Empty, message);

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
        var link = $"{_app.FrontendUrl}/reset-password?email={Uri.EscapeDataString(user.Email!)}&token={encodedToken}";

        var (subject, body) = EmailTemplates.ResetPassword(user.FullName, link);
        await _emailQueue.EnqueueAsync(user.Email!, subject, body);

        return GenericResponse<string>.Ok(string.Empty, message);
    }

    public async Task<GenericResponse<string>> ResetPasswordAsync(ResetPasswordDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email.Trim().ToLower());
        if (user is null)
            return GenericResponse<string>.Fail("Линк нодуруст ё кӯҳна аст");

        string token;
        try
        {
            token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(dto.Token));
        }
        catch (FormatException)
        {
            return GenericResponse<string>.Fail("Линк нодуруст ё кӯҳна аст");
        }

        var result = await _userManager.ResetPasswordAsync(user, token, dto.NewPassword);
        if (!result.Succeeded)
            return GenericResponse<string>.Fail("Линк нодуруст ё кӯҳна аст", 400, ErrorsOf(result));

        return GenericResponse<string>.Ok(string.Empty, "Парол иваз шуд. Акнун ворид шавед");
    }

    public async Task<GenericResponse<string>> ChangePasswordAsync(int userId, ChangePasswordDto dto)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return GenericResponse<string>.Fail("Корбар ёфт нашуд", 404);

        var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
        if (!result.Succeeded)
            return GenericResponse<string>.Fail("Парол иваз нашуд", 400, ErrorsOf(result));

        return GenericResponse<string>.Ok(string.Empty, "Парол иваз шуд");
    }

    private static List<string> ErrorsOf(IdentityResult result) =>
        result.Errors.Select(e => e.Description).ToList();

    private static UserDto ToDto(AppUser u, string role) => new()
    {
        Id = u.Id,
        FullName = u.FullName,
        UserName = u.UserName!,
        Email = u.Email!,
        PhoneNumber = u.PhoneNumber,
        Role = role,
        IsActive = u.IsActive,
        CreatedAt = u.CreatedAt
    };
}
