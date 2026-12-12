using Application.DTOs.StudentGroup;
using Application.Interfaces;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Extensions;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[Authorize]
public class StudentGroupsController(
    IStudentGroupService studentGroupService,
    IGroupService groupService) : BaseController
{
    private readonly IStudentGroupService _service = studentGroupService;
    private readonly IGroupService _groups = groupService;

    [HttpGet("group/{groupId:int}")]
    [Authorize(Roles = Roles.Staff)]
    public async Task<IActionResult> GetByGroupId(int groupId)
    {
        if (User.IsInRole(Roles.Mentor))
        {
            var access = await _groups.GetByIdAsync(groupId, User.GetUserId());
            if (!access.Success)
                return StatusCode(access.Code, access);
        }

        return Result(await _service.GetByGroupIdAsync(groupId));
    }

    [HttpGet("student/{studentId:int}")]
    [Authorize(Roles = Roles.Staff)]
    public async Task<IActionResult> GetByStudentId(int studentId) =>
        Result(await _service.GetByStudentIdAsync(studentId));

    [HttpPost]
    [Authorize(Roles = Roles.AdminOrManager)]
    public async Task<IActionResult> Add(AddStudentGroupDto dto) =>
        Result(await _service.AddAsync(dto));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.AdminOrManager)]
    public async Task<IActionResult> Delete(int id) =>
        Result(await _service.DeleteAsync(id));
}