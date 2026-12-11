using Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
public abstract class BaseController : ControllerBase
{
    protected IActionResult Result<T>(GenericResponse<T> response) => StatusCode(response.Code, response);
}
