using Application.DTOs.Auth;
using Application.Interfaces;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Extensions;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
public class AuthController(IAuthService auth, IUserService users) : BaseController
{
    private readonly IAuthService _auth = auth;
    private readonly IUserService _users = users;

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto) =>
        Result(await _auth.LoginAsync(dto));

    [Authorize(Roles = Roles.Admin)]
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto) =>
        Result(await _auth.RegisterAsync(dto));

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me() =>
        Result(await _users.GetByIdAsync(User.GetUserId()));

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordDto dto) =>
        Result(await _auth.ChangePasswordAsync(User.GetUserId(), dto));

    [AllowAnonymous]
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto) =>
        Result(await _auth.ForgotPasswordAsync(dto));

    [AllowAnonymous]
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordDto dto) =>
        Result(await _auth.ResetPasswordAsync(dto));
}
