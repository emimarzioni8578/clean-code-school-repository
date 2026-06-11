using MediatR;
using SchoolApi.Application.Abstractions.Messaging;
using SchoolApi.Application.Abstractions.Repositories;
using SchoolApi.Application.Dtos;
using SchoolApi.Application.Mappers;

namespace SchoolApi.Application.Features.Courses.Queries;

public sealed record GetCoursesQuery() : IQuery<IReadOnlyList<CourseDto>>;

public sealed class GetCoursesQueryHandler : IRequestHandler<GetCoursesQuery, IReadOnlyList<CourseDto>>
{
    private readonly ICourseRepository _courseRepository;

    public GetCoursesQueryHandler(ICourseRepository courseRepository)
    {
        _courseRepository = courseRepository;
    }

    public async Task<IReadOnlyList<CourseDto>> Handle(GetCoursesQuery request, CancellationToken cancellationToken)
    {
        var courses = await _courseRepository.GetAllWithDepartmentAsync(cancellationToken);
        return courses.Select(CourseMapper.ToDto).ToList();
    }
}
