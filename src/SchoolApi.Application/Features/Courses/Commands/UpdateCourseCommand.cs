using MediatR;
using SchoolApi.Application.Abstractions.Messaging;
using SchoolApi.Application.Abstractions.Repositories;
using SchoolApi.Application.Common;
using SchoolApi.Application.Dtos;
using SchoolApi.Application.Mappers;

namespace SchoolApi.Application.Features.Courses.Commands;

public sealed record UpdateCourseCommand(
    int Id,
    string Title,
    int Credits,
    int DepartmentId) : ICommand<ServiceResult>;

public sealed class UpdateCourseCommandHandler : IRequestHandler<UpdateCourseCommand, ServiceResult>
{
    private readonly ICourseRepository _courseRepository;
    private readonly IDepartmentRepository _departmentRepository;

    public UpdateCourseCommandHandler(
        ICourseRepository courseRepository,
        IDepartmentRepository departmentRepository)
    {
        _courseRepository = courseRepository;
        _departmentRepository = departmentRepository;
    }

    public async Task<ServiceResult> Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
    {
        var course = await _courseRepository.GetByIdAsync(request.Id, trackChanges: true, cancellationToken);
        if (course is null)
        {
            return ServiceResult.NotFound($"Course with id {request.Id} was not found.");
        }

        var departmentExists = await _departmentRepository.ExistsAsync(request.DepartmentId, cancellationToken);
        if (!departmentExists)
        {
            return ServiceResult.Validation("Department does not exist.");
        }

        CourseMapper.ApplyUpdate(course, new UpdateCourseRequest(
            request.Title,
            request.Credits,
            request.DepartmentId));

        await _courseRepository.SaveChangesAsync(cancellationToken);

        return ServiceResult.Success();
    }
}
