using MediatR;
using SchoolApi.Application.Abstractions.Messaging;
using SchoolApi.Application.Abstractions.Repositories;
using SchoolApi.Application.Common;
using SchoolApi.Application.Dtos;
using SchoolApi.Application.Mappers;

namespace SchoolApi.Application.Features.Courses.Commands;

public sealed record CreateCourseCommand(
    int CourseId,
    string Title,
    int Credits,
    int DepartmentId) : ICommand<ServiceResult<CourseDto>>;

public sealed class CreateCourseCommandHandler : IRequestHandler<CreateCourseCommand, ServiceResult<CourseDto>>
{
    private readonly ICourseRepository _courseRepository;
    private readonly IDepartmentRepository _departmentRepository;

    public CreateCourseCommandHandler(
        ICourseRepository courseRepository,
        IDepartmentRepository departmentRepository)
    {
        _courseRepository = courseRepository;
        _departmentRepository = departmentRepository;
    }

    public async Task<ServiceResult<CourseDto>> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
    {
        var departmentExists = await _departmentRepository.ExistsAsync(request.DepartmentId, cancellationToken);
        if (!departmentExists)
        {
            return ServiceResult<CourseDto>.Validation("Department does not exist.");
        }

        var exists = await _courseRepository.ExistsAsync(request.CourseId, cancellationToken);
        if (exists)
        {
            return ServiceResult<CourseDto>.Conflict("A course with this id already exists.");
        }

        var course = CourseMapper.ToEntity(new CreateCourseRequest(
            request.CourseId,
            request.Title,
            request.Credits,
            request.DepartmentId));

        _courseRepository.Add(course);
        await _courseRepository.SaveChangesAsync(cancellationToken);

        var createdCourse = await _courseRepository.GetDetailsByIdAsync(course.CourseId, cancellationToken);
        return ServiceResult<CourseDto>.Success(CourseMapper.ToDto(createdCourse!));
    }
}
