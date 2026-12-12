using Application.DTOs.Student;
using Application.Interfaces;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[Authorize(Roles = Roles.AdminOrManager)]
public class StudentsController(IStudentService studentService) : BaseController
{
    private readonly IStudentService _service = studentService;

    [HttpGet]
    public async Task<IActionResult> GetStudents([FromQuery] StudentFilter filter) =>
        Result(await _service.GetStudentsAsync(filter));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetStudent(int id) =>
        Result(await _service.GetStudentAsync(id));

    [HttpGet("{id:int}/profile")]
    public async Task<IActionResult> GetStudentProfile(int id) =>
        Result(await _service.GetStudentProfileAsync(id));

    [HttpPost]
    public async Task<IActionResult> AddStudent(CreateStudentDto dto) =>
        Result(await _service.AddStudentAsync(dto));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateStudent(int id, UpdateStudentDto dto) =>
        Result(await _service.UpdateStudentAsync(id, dto));

    [HttpPatch("{id:int}/activate")]
    public async Task<IActionResult> ActivateStudent(int id) =>
        Result(await _service.ActivateStudentAsync(id));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteStudent(int id) =>
        Result(await _service.DeleteStudentAsync(id));
}