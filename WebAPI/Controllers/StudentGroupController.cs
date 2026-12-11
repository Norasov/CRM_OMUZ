using Application.DTOs.StudentGroup;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Diagnostics;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentGroupController(
    IStudentGroupService studentGroupService) : ControllerBase
{
    private readonly IStudentGroupService service = studentGroupService;

    [HttpGet("group/{groupId:int}")]
    public async Task<IActionResult> GetByGroupId(int groupId)
    {
        var result = await service.GetByGroupIdAsync(groupId);
        return result.Success 
        ? Ok(result) : BadRequest(result);
    }

    [HttpGet("student/{student:int}")]
    public async Task<IActionResult> GetByStudentId(int studentId)
    {
        var result = await service.GetByStudentIdAsync(studentId);
        return result.Success
        ? Ok(result) : BadRequest(result);
    }

    [HttpPost]
    public async Task<IActionResult> AddStudentGroup([FromBody] AddStudentGroupDto dto)
    {
        var result = await service.AddAsync(dto);
        return result.Success
        ? Ok(result) : BadRequest(result);
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteStudentGroup(int id)
    {
        var result = await service.DeleteAsync(id);
        return result.Success
        ? Ok(result) : BadRequest(result);
    }
}
