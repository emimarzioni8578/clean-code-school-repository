using MediatR;
using SchoolApi.Application.Abstractions.Messaging;
using SchoolApi.Application.Abstractions.Repositories;
using SchoolApi.Application.Common;

namespace SchoolApi.Application.Features.Students.Commands;

public sealed record DeleteStudentCommand(int Id) : ICommand<ServiceResult>;

public sealed class DeleteStudentCommandHandler : IRequestHandler<DeleteStudentCommand, ServiceResult>
{
    private readonly IStudentRepository _studentRepository;

    public DeleteStudentCommandHandler(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public async Task<ServiceResult> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
    {
        var student = await _studentRepository.GetByIdAsync(request.Id, trackChanges: true, cancellationToken);
        if (student is null)
        {
            return ServiceResult.NotFound($"Student with id {request.Id} was not found.");
        }

        var hasGrades = await _studentRepository.HasGradesAsync(request.Id, cancellationToken);
        if (hasGrades)
        {
            return ServiceResult.Conflict("Cannot delete the student because it has grades assigned.");
        }

        _studentRepository.Remove(student);
        await _studentRepository.SaveChangesAsync(cancellationToken);

        return ServiceResult.Success();
    }
}
