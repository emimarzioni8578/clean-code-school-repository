using MediatR;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.Application.Dtos;
using SchoolApi.Application.Features.Courses.Commands;
using SchoolApi.Application.Features.Courses.Queries;

namespace SchoolApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CoursesController : ApiControllerBase
{
    private readonly ISender _sender;

    public CoursesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CourseDto>>> GetAll(CancellationToken cancellationToken)
    {
        var courses = await _sender.Send(new GetCoursesQuery(), cancellationToken);
        return Ok(courses);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CourseDto>> GetById([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetCourseByIdQuery(id), cancellationToken);
        return ToActionResult(result);
    }

    [HttpPost]
    public async Task<ActionResult<CourseDto>> Create(
        [FromBody] CreateCourseRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CreateCourseCommand(request.CourseId, request.Title, request.Credits, request.DepartmentId),
            cancellationToken);

        if (!result.IsSuccess)
        {
            return ToActionResult(result);
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.CourseId }, result.Value);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        [FromRoute] int id,
        [FromBody] UpdateCourseRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new UpdateCourseCommand(id, request.Title, request.Credits, request.DepartmentId),
            cancellationToken);

        return ToActionResult(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new DeleteCourseCommand(id), cancellationToken);
        return ToActionResult(result);
    }
}
