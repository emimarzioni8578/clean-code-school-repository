using MediatR;
using SchoolApi.Application.Abstractions.Messaging;
using SchoolApi.Application.Abstractions.Repositories;
using SchoolApi.Application.Common;
using SchoolApi.Application.Dtos;
using SchoolApi.Application.Mappers;

namespace SchoolApi.Application.Features.Students.Queries;

public sealed record GetStudentByIdQuery(int Id) : IQuery<ServiceResult<StudentDto>>;

public sealed class GetStudentByIdQueryHandler : IRequestHandler<GetStudentByIdQuery, ServiceResult<StudentDto>>
{
    private readonly IStudentRepository _studentRepository;

    public GetStudentByIdQueryHandler(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public async Task<ServiceResult<StudentDto>> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken)
    {
        var student = await _studentRepository.GetByIdAsync(request.Id, trackChanges: false, cancellationToken);

        return student is null
            ? ServiceResult<StudentDto>.NotFound($"Student with id {request.Id} was not found.")
            : ServiceResult<StudentDto>.Success(StudentMapper.ToDto(student));
    }
}
