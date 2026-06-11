using MediatR;
using SchoolApi.Application.Abstractions.Messaging;
using SchoolApi.Application.Abstractions.Repositories;
using SchoolApi.Application.Common;
using SchoolApi.Application.Dtos;
using SchoolApi.Application.Mappers;

namespace SchoolApi.Application.Features.Students.Commands;

public sealed record UpdateStudentCommand(
    int Id,
    string FirstName,
    string LastName,
    DateTime EnrollmentDate) : ICommand<ServiceResult>;

public sealed class UpdateStudentCommandHandler : IRequestHandler<UpdateStudentCommand, ServiceResult>
{
    private readonly IStudentRepository _studentRepository;

    public UpdateStudentCommandHandler(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public async Task<ServiceResult> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
    {
        var student = await _studentRepository.GetByIdAsync(request.Id, trackChanges: true, cancellationToken);
        if (student is null)
        {
            return ServiceResult.NotFound($"Student with id {request.Id} was not found.");
        }

        StudentMapper.ApplyUpdate(student, new UpdateStudentRequest(
            request.FirstName,
            request.LastName,
            request.EnrollmentDate));

        await _studentRepository.SaveChangesAsync(cancellationToken);

        return ServiceResult.Success();
    }
}
