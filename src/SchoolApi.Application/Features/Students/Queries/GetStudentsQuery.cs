using MediatR;
using SchoolApi.Application.Abstractions.Messaging;
using SchoolApi.Application.Abstractions.Repositories;
using SchoolApi.Application.Dtos;
using SchoolApi.Application.Mappers;

namespace SchoolApi.Application.Features.Students.Queries;

public sealed record GetStudentsQuery() : IQuery<IReadOnlyList<StudentDto>>;

public sealed class GetStudentsQueryHandler : IRequestHandler<GetStudentsQuery, IReadOnlyList<StudentDto>>
{
    private readonly IStudentRepository _studentRepository;

    public GetStudentsQueryHandler(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public async Task<IReadOnlyList<StudentDto>> Handle(GetStudentsQuery request, CancellationToken cancellationToken)
    {
        var students = await _studentRepository.GetAllAsync(cancellationToken);
        return students.Select(StudentMapper.ToDto).ToList();
    }
}
