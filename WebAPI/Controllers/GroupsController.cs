using Application.DTOs.Group;
using Application.Interfaces;
using Domain.Constants;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Extensions;

namespace WebAPI.Controllers;

[Route("api/groups")]
[Authorize(Roles = Roles.Staff)]
public class GroupsController(IGroupService groupService) : BaseController
{
    private readonly IGroupService _groupService = groupService;

    private int? MentorUserId => User.IsInRole(Roles.Mentor) ? User.GetUserId() : null;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GroupStatus? status = null) =>
        Result(await _groupService.GetAllAsync(status, MentorUserId));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) =>
        Result(await _groupService.GetByIdAsync(id, MentorUserId));

    [HttpGet("course/{courseId:int}")]
    public async Task<IActionResult> GetByCourseId(int courseId) =>
        Result(await _groupService.GetByCourseIdAsync(courseId, MentorUserId));

    [HttpGet("mentor/{mentorId:int}")]
    public async Task<IActionResult> GetByMentorId(int mentorId) =>
        Result(await _groupService.GetByMentorIdAsync(mentorId, MentorUserId));

    [HttpGet("schedule")]
    public async Task<IActionResult> GetSchedule() =>
        Result(await _groupService.GetScheduleAsync(MentorUserId));

    [HttpPost]
    [Authorize(Roles = Roles.AdminOrManager)]
    public async Task<IActionResult> Create([FromBody] CreateGroupDto dto) =>
        Result(await _groupService.CreateAsync(dto));

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.AdminOrManager)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateGroupDto dto) =>
        Result(await _groupService.UpdateAsync(id, dto));

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = Roles.AdminOrManager)]
    public async Task<IActionResult> ChangeStatus(int id, [FromBody] ChangeGroupStatusDto dto) =>
        Result(await _groupService.ChangeStatusAsync(id, dto.Status));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.AdminOrManager)]
    public async Task<IActionResult> Delete(int id) =>
        Result(await _groupService.DeleteAsync(id));
}
