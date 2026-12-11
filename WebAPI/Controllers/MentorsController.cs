using Application.DTOs.Mentor;
using Application.Interfaces;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
public class MentorsController(IMentorService mentors) : BaseController
{
    private readonly IMentorService _mentors = mentors;

    [HttpGet]
    [Authorize(Roles = Roles.AdminOrManager)]
    public async Task<IActionResult> GetAll([FromQuery] MentorFilter filter) =>
        Result(await _mentors.GetAllAsync(filter));

    [HttpGet("{id:int}")]
    [Authorize(Roles = Roles.AdminOrManager)]
    public async Task<IActionResult> GetById(int id) =>
        Result(await _mentors.GetByIdAsync(id));

    [HttpGet("course/{courseId:int}")]
    [Authorize(Roles = Roles.AdminOrManager)]
    public async Task<IActionResult> GetByCourse(int courseId) =>
        Result(await _mentors.GetByCourseAsync(courseId));

    [HttpGet("{id:int}/statistics")]
    [Authorize(Roles = Roles.AdminOrManager)]
    public async Task<IActionResult> GetStatistics(int id) =>
        Result(await _mentors.GetStatisticsAsync(id));

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Create(CreateMentorDto dto) =>
        Result(await _mentors.CreateAsync(dto));

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Update(int id, UpdateMentorDto dto) =>
        Result(await _mentors.UpdateAsync(id, dto));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id) =>
        Result(await _mentors.DeleteAsync(id));
}
