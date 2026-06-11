using MediatR;
using SchoolApi.Application.Abstractions.Messaging;
using SchoolApi.Application.Abstractions.Repositories;
using SchoolApi.Application.Common;
using SchoolApi.Application.Dtos;
using SchoolApi.Application.Mappers;

namespace SchoolApi.Application.Features.Courses.Queries;

public sealed record GetCourseByIdQuery(int Id) : IQuery<ServiceResult<CourseDto>>;

public sealed class GetCourseByIdQueryHandler : IRequestHandler<GetCourseByIdQuery, ServiceResult<CourseDto>>
{
    private readonly ICourseRepository _courseRepository;

    public GetCourseByIdQueryHandler(ICourseRepository courseRepository)
    {
        _courseRepository = courseRepository;
    }

    public async Task<ServiceResult<CourseDto>> Handle(GetCourseByIdQuery request, CancellationToken cancellationToken)
    {
        var course = await _courseRepository.GetDetailsByIdAsync(request.Id, cancellationToken);

        return course is null
            ? ServiceResult<CourseDto>.NotFound($"Course with id {request.Id} was not found.")
            : ServiceResult<CourseDto>.Success(CourseMapper.ToDto(course));
    }
}
