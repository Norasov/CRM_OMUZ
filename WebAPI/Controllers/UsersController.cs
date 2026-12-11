using Application.DTOs.Users;
using Application.Interfaces;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Extensions;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[Authorize(Roles = Roles.Admin)]
public class UsersController(IUserService users) : BaseController
{
    private readonly IUserService _users = users;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] UserFilter filter) =>
        Result(await _users.GetAllAsync(filter));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) =>
        Result(await _users.GetByIdAsync(id));

    [HttpPatch("{id:int}/active")]
    public async Task<IActionResult> SetActive(int id, SetUserActiveDto dto) =>
        Result(await _users.SetActiveAsync(id, dto.IsActive, User.GetUserId()));

    [HttpGet("roles")]
    public IActionResult GetRoles() =>
        Result(Application.Common.GenericResponse<string[]>.Ok(Roles.All));
}
