using Application.DTOs.Group;
using Application.Interfaces;
using Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GroupController(IGroupService groupService) : ControllerBase
{
    private readonly IGroupService _groupService = groupService;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GroupStatus? status = null)
    {
        var result = await _groupService.GetAllAsync(status);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _groupService.GetByIdAsync(id);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpGet("by-course/{courseId:int}")]
    public async Task<IActionResult> GetByCourseId(int courseId)
    {
        var result = await _groupService.GetByCourseIdAsync(courseId);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpGet("by-mentor/{mentorId:int}")]
    public async Task<IActionResult> GetByMentorId(int mentorId)
    {
        var result = await _groupService.GetByMentorIdAsync(mentorId);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpGet("schedule")]
    public async Task<IActionResult> GetSchedule()
    {
        var result = await _groupService.GetScheduleAsync();
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateGroupDto dto)
    {
        var result = await _groupService.CreateAsync(dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateGroupDto dto)
    {
        var result = await _groupService.UpdateAsync(id, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> ChangeStatus(int id, [FromBody] ChangeGroupStatusDto dto)
    {
        var result = await _groupService.ChangeStatusAsync(id, dto.Status);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _groupService.DeleteAsync(id);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}