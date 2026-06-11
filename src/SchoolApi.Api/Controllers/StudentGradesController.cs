using MediatR;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.Application.Dtos;
using SchoolApi.Application.Features.StudentGrades.Commands;
using SchoolApi.Application.Features.StudentGrades.Queries;

namespace SchoolApi.Api.Controllers;

[ApiController]
[Route("api/student-grades")]
public sealed class StudentGradesController : ApiControllerBase
{
    private readonly ISender _sender;

    public StudentGradesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StudentGradeDto>>> GetAll(CancellationToken cancellationToken)
    {
        var studentGrades = await _sender.Send(new GetStudentGradesQuery(), cancellationToken);
        return Ok(studentGrades);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentGradeDto>> GetById([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetStudentGradeByIdQuery(id), cancellationToken);
        return ToActionResult(result);
    }

    [HttpPost]
    public async Task<ActionResult<StudentGradeDto>> Create(
        [FromBody] CreateStudentGradeRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CreateStudentGradeCommand(request.StudentId, request.CourseId, request.Grade),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return ToActionResult(result);
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.EnrollmentId }, result.Value);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        [FromRoute] int id,
        [FromBody] UpdateStudentGradeRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new UpdateStudentGradeCommand(id, request.Grade), cancellationToken);
        return ToActionResult(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new DeleteStudentGradeCommand(id), cancellationToken);
        return ToActionResult(result);
    }
}
