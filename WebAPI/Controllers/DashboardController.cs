using Application.Interfaces;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[Authorize(Roles = Roles.AdminOrManager)]
public class DashboardController(IDashboardService dashboardService) : BaseController
{
    private readonly IDashboardService _service = dashboardService;

    [HttpGet]
    public async Task<IActionResult> Get() =>
        Result(await _service.GetAsync());
}
