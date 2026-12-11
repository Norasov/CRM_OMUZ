using Application.DTOs.Lead;
using Application.Interfaces;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[Authorize(Roles = Roles.AdminOrManager)]
public class LeadsController(ILeadService leadService) : BaseController
{
    private readonly ILeadService _service = leadService;

    [HttpGet]
    public async Task<IActionResult> GetLeads([FromQuery] LeadFilter filter) =>
        Result(await _service.GetLeadsAsync(filter));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetLead(int id) =>
        Result(await _service.GetLeadAsync(id));

    [HttpPost]
    public async Task<IActionResult> AddLead(CreateLeadDto dto) =>
        Result(await _service.AddLeadAsync(dto));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateLead(int id, UpdateLeadDto dto) =>
        Result(await _service.UpdateLeadAsync(id, dto));

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateLeadStatus(int id, UpdateLeadStatusDto dto) =>
        Result(await _service.UpdateLeadStatusAsync(id, dto));

    [HttpPost("{id:int}/convert")]
    public async Task<IActionResult> ConvertToStudent(int id) =>
        Result(await _service.ConvertToStudentAsync(id));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteLead(int id) =>
        Result(await _service.DeleteLeadAsync(id));
}