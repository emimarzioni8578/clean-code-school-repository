using MediatR;
using SchoolApi.Application.Abstractions.Messaging;
using SchoolApi.Application.Abstractions.Repositories;
using SchoolApi.Application.Dtos;
using SchoolApi.Application.Mappers;

namespace SchoolApi.Application.Features.StudentGrades.Queries;

public sealed record GetStudentGradesQuery() : IQuery<IReadOnlyList<StudentGradeDto>>;

public sealed class GetStudentGradesQueryHandler : IRequestHandler<GetStudentGradesQuery, IReadOnlyList<StudentGradeDto>>
{
    private readonly IStudentGradeRepository _studentGradeRepository;

    public GetStudentGradesQueryHandler(IStudentGradeRepository studentGradeRepository)
    {
        _studentGradeRepository = studentGradeRepository;
    }

    public async Task<IReadOnlyList<StudentGradeDto>> Handle(GetStudentGradesQuery request, CancellationToken cancellationToken)
    {
        var grades = await _studentGradeRepository.GetAllDetailsAsync(cancellationToken);
        return grades.Select(StudentGradeMapper.ToDto).ToList();
    }
}
