using MediatR;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.Application.Dtos;
using SchoolApi.Application.Features.Students.Commands;
using SchoolApi.Application.Features.Students.Queries;

namespace SchoolApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class StudentsController : ApiControllerBase
{
    private readonly ISender _sender;

    public StudentsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StudentDto>>> GetAll(CancellationToken cancellationToken)
    {
        var students = await _sender.Send(new GetStudentsQuery(), cancellationToken);
        return Ok(students);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentDto>> GetById([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetStudentByIdQuery(id), cancellationToken);
        return ToActionResult(result);
    }

    [HttpPost]
    public async Task<ActionResult<StudentDto>> Create(
        [FromBody] CreateStudentRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CreateStudentCommand(request.FirstName, request.LastName, request.EnrollmentDate),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return ToActionResult(result);
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.PersonId }, result.Value);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        [FromRoute] int id,
        [FromBody] UpdateStudentRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new UpdateStudentCommand(id, request.FirstName, request.LastName, request.EnrollmentDate),
            cancellationToken);

        return ToActionResult(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new DeleteStudentCommand(id), cancellationToken);
        return ToActionResult(result);
    }
}
