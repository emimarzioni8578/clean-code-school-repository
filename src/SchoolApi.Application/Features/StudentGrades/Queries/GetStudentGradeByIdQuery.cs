using MediatR;
using SchoolApi.Application.Abstractions.Messaging;
using SchoolApi.Application.Abstractions.Repositories;
using SchoolApi.Application.Common;
using SchoolApi.Application.Dtos;
using SchoolApi.Application.Mappers;

namespace SchoolApi.Application.Features.StudentGrades.Queries;

public sealed record GetStudentGradeByIdQuery(int Id) : IQuery<ServiceResult<StudentGradeDto>>;

public sealed class GetStudentGradeByIdQueryHandler : IRequestHandler<GetStudentGradeByIdQuery, ServiceResult<StudentGradeDto>>
{
    private readonly IStudentGradeRepository _studentGradeRepository;

    public GetStudentGradeByIdQueryHandler(IStudentGradeRepository studentGradeRepository)
    {
        _studentGradeRepository = studentGradeRepository;
    }

    public async Task<ServiceResult<StudentGradeDto>> Handle(GetStudentGradeByIdQuery request, CancellationToken cancellationToken)
    {
        var grade = await _studentGradeRepository.GetDetailsByIdAsync(request.Id, cancellationToken);

        return grade is null
            ? ServiceResult<StudentGradeDto>.NotFound($"Student grade with id {request.Id} was not found.")
            : ServiceResult<StudentGradeDto>.Success(StudentGradeMapper.ToDto(grade));
    }
}
