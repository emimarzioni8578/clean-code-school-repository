using MediatR;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.Application.Dtos;
using SchoolApi.Application.Features.Departments.Commands;
using SchoolApi.Application.Features.Departments.Queries;

namespace SchoolApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class DepartmentsController : ApiControllerBase
{
    private readonly ISender _sender;

    public DepartmentsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DepartmentDto>>> GetAll(CancellationToken cancellationToken)
    {
        var departments = await _sender.Send(new GetDepartmentsQuery(), cancellationToken);
        return Ok(departments);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DepartmentDto>> GetById([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetDepartmentByIdQuery(id), cancellationToken);
        return ToActionResult(result);
    }

    [HttpPost]
    public async Task<ActionResult<DepartmentDto>> Create(
        [FromBody] CreateDepartmentRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CreateDepartmentCommand(
                request.DepartmentId,
                request.Name,
                request.Budget,
                request.StartDate,
                request.Administrator),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return ToActionResult(result);
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.DepartmentId }, result.Value);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        [FromRoute] int id,
        [FromBody] UpdateDepartmentRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new UpdateDepartmentCommand(
                id,
                request.Name,
                request.Budget,
                request.StartDate,
                request.Administrator),
            cancellationToken);

        return ToActionResult(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new DeleteDepartmentCommand(id), cancellationToken);
        return ToActionResult(result);
    }
}
