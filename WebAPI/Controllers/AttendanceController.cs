using Application.DTOs.Attendance;
using Application.Interfaces;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Extensions;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
public class AttendanceController(IAttendanceService attendance) : BaseController
{
    private readonly IAttendanceService _attendance = attendance;

    private const string AdminOrMentor = $"{Roles.Admin},{Roles.Mentor}";

    [HttpPost]
    [Authorize(Roles = AdminOrMentor)]
    public async Task<IActionResult> Create(CreateGroupAttendanceDto dto) =>
        Result(await _attendance.CreateAsync(dto, User.GetUserId(), User.IsInRole(Roles.Mentor)));

    [HttpGet("group/{groupId:int}")]
    [Authorize(Roles = Roles.Staff)]
    public async Task<IActionResult> GetByGroup(int groupId, [FromQuery] DateOnly? date) =>
        Result(await _attendance.GetByGroupAsync(groupId, date, User.GetUserId(), User.IsInRole(Roles.Mentor)));

    [HttpGet("student/{studentId:int}")]
    [Authorize(Roles = Roles.AdminOrManager)]
    public async Task<IActionResult> GetByStudent(int studentId) =>
        Result(await _attendance.GetByStudentAsync(studentId));

    [HttpGet("student/{studentId:int}/percent")]
    [Authorize(Roles = Roles.AdminOrManager)]
    public async Task<IActionResult> GetPercent(int studentId) =>
        Result(await _attendance.GetPercentAsync(studentId));

    [HttpPut("{id:int}")]
    [Authorize(Roles = AdminOrMentor)]
    public async Task<IActionResult> Update(int id, UpdateAttendanceDto dto) =>
        Result(await _attendance.UpdateAsync(id, dto, User.GetUserId(), User.IsInRole(Roles.Mentor)));
}
