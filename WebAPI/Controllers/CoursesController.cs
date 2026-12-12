using Application.DTOs.Course;
using Application.Interfaces;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[Authorize]
public class CoursesController(ICourseService courses) : BaseController
{
    private readonly ICourseService _courses = courses;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] CourseFilter filter) =>
        Result(await _courses.GetAllAsync(filter));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) =>
        Result(await _courses.GetByIdAsync(id));

    [HttpPost]
    [Authorize(Roles = Roles.AdminOrManager)]
    public async Task<IActionResult> Create(CreateCourseDto dto) =>
        Result(await _courses.CreateAsync(dto));

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.AdminOrManager)]
    public async Task<IActionResult> Update(int id, UpdateCourseDto dto) =>
        Result(await _courses.UpdateAsync(id, dto));

    [HttpPatch("{id:int}/active")]
    [Authorize(Roles = Roles.AdminOrManager)]
    public async Task<IActionResult> SetActive(int id, SetCourseActiveDto dto) =>
        Result(await _courses.SetActiveAsync(id, dto.IsActive));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.AdminOrManager)]
    public async Task<IActionResult> Delete(int id) =>
        Result(await _courses.DeleteAsync(id));
}
