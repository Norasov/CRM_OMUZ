using Application.Common;
using Application.DTOs.Group;
using Application.Interfaces;
using Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
public class GroupController(IGroupService groupService) : BaseController
{
    private readonly IGroupService _groupService = groupService;

    [HttpGet]
    public async Task<ActionResult<GenericResponse<List<GetGroupDto>>>> GetAll([FromQuery] GroupStatus? status = null)
    {
        var result = await _groupService.GetAllAsync(status);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<GenericResponse<GetGroupDto>>> GetById(int id)
    {
        var result = await _groupService.GetByIdAsync(id);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpGet("course/{courseId:int}")]
    public async Task<ActionResult<GenericResponse<List<GetGroupDto>>>> GetByCourseId(int courseId)
    {
        var result = await _groupService.GetByCourseIdAsync(courseId);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpGet("mentor/{mentorId:int}")]
    public async Task<ActionResult<GenericResponse<List<GetGroupDto>>>> GetByMentorId(int mentorId)
    {
        var result = await _groupService.GetByMentorIdAsync(mentorId);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpGet("schedule")]
    public async Task<ActionResult<GenericResponse<List<GetGroupDto>>>> GetSchedule()
    {
        var result = await _groupService.GetScheduleAsync();
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost]
    public async Task<ActionResult<GenericResponse<GetGroupDto>>> Create([FromBody] CreateGroupDto dto)
    {
        var result = await _groupService.CreateAsync(dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<GenericResponse<GetGroupDto>>> Update(int id, [FromBody] UpdateGroupDto dto)
    {
        var result = await _groupService.UpdateAsync(id, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<GenericResponse<GetGroupDto>>> ChangeStatus(int id, [FromQuery] GroupStatus status)
    {
        var result = await _groupService.ChangeStatusAsync(id, status);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<GenericResponse<bool>>> Delete(int id)
    {
        var result = await _groupService.DeleteAsync(id);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}