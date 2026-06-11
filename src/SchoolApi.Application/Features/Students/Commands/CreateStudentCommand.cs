using MediatR;
using SchoolApi.Application.Abstractions.Messaging;
using SchoolApi.Application.Abstractions.Repositories;
using SchoolApi.Application.Common;
using SchoolApi.Application.Dtos;
using SchoolApi.Application.Mappers;

namespace SchoolApi.Application.Features.Students.Commands;

public sealed record CreateStudentCommand(
    string FirstName,
    string LastName,
    DateTime EnrollmentDate) : ICommand<ServiceResult<StudentDto>>;

public sealed class CreateStudentCommandHandler : IRequestHandler<CreateStudentCommand, ServiceResult<StudentDto>>
{
    private readonly IStudentRepository _studentRepository;

    public CreateStudentCommandHandler(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public async Task<ServiceResult<StudentDto>> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
    {
        var student = StudentMapper.ToEntity(new CreateStudentRequest(
            request.FirstName,
            request.LastName,
            request.EnrollmentDate));

        _studentRepository.Add(student);
        await _studentRepository.SaveChangesAsync(cancellationToken);

        return ServiceResult<StudentDto>.Success(StudentMapper.ToDto(student));
    }
}
