using MediatR;
using SchoolApi.Application.Abstractions.Messaging;
using SchoolApi.Application.Abstractions.Repositories;
using SchoolApi.Application.Common;

namespace SchoolApi.Application.Features.Courses.Commands;

public sealed record DeleteCourseCommand(int Id) : ICommand<ServiceResult>;

public sealed class DeleteCourseCommandHandler : IRequestHandler<DeleteCourseCommand, ServiceResult>
{
    private readonly ICourseRepository _courseRepository;

    public DeleteCourseCommandHandler(ICourseRepository courseRepository)
    {
        _courseRepository = courseRepository;
    }

    public async Task<ServiceResult> Handle(DeleteCourseCommand request, CancellationToken cancellationToken)
    {
        var course = await _courseRepository.GetByIdAsync(request.Id, trackChanges: true, cancellationToken);
        if (course is null)
        {
            return ServiceResult.NotFound($"Course with id {request.Id} was not found.");
        }

        var hasGrades = await _courseRepository.HasGradesAsync(request.Id, cancellationToken);
        if (hasGrades)
        {
            return ServiceResult.Conflict("Cannot delete the course because it has grades assigned.");
        }

        _courseRepository.Remove(course);
        await _courseRepository.SaveChangesAsync(cancellationToken);

        return ServiceResult.Success();
    }
}
