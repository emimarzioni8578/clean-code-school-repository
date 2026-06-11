using Microsoft.AspNetCore.Mvc;
using SchoolApi.Application.Common;

namespace SchoolApi.Api.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected ActionResult<T> ToActionResult<T>(ServiceResult<T> result)
    {
        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        return ToErrorActionResult(result.Error);
    }

    protected IActionResult ToActionResult(ServiceResult result)
    {
        if (result.IsSuccess)
        {
            return NoContent();
        }

        return ToErrorActionResult(result.Error);
    }

    private ActionResult ToErrorActionResult(ServiceError? error)
    {
        if (error is null)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, "Unexpected service error.");
        }

        return error.Type switch
        {
            ServiceErrorType.Validation => BadRequest(error.Message),
            ServiceErrorType.NotFound => NotFound(error.Message),
            ServiceErrorType.Conflict => Conflict(error.Message),
            _ => StatusCode(StatusCodes.Status500InternalServerError, error.Message)
        };
    }
}
