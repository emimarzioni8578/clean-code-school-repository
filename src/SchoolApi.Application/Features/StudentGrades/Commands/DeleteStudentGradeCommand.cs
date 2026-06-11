using MediatR;
using SchoolApi.Application.Abstractions.Messaging;
using SchoolApi.Application.Abstractions.Repositories;
using SchoolApi.Application.Common;

namespace SchoolApi.Application.Features.StudentGrades.Commands;

public sealed record DeleteStudentGradeCommand(int Id) : ICommand<ServiceResult>;

public sealed class DeleteStudentGradeCommandHandler : IRequestHandler<DeleteStudentGradeCommand, ServiceResult>
{
    private readonly IStudentGradeRepository _studentGradeRepository;

    public DeleteStudentGradeCommandHandler(IStudentGradeRepository studentGradeRepository)
    {
        _studentGradeRepository = studentGradeRepository;
    }

    public async Task<ServiceResult> Handle(DeleteStudentGradeCommand request, CancellationToken cancellationToken)
    {
        var studentGrade = await _studentGradeRepository.GetByIdAsync(request.Id, trackChanges: true, cancellationToken);
        if (studentGrade is null)
        {
            return ServiceResult.NotFound($"Student grade with id {request.Id} was not found.");
        }

        _studentGradeRepository.Remove(studentGrade);
        await _studentGradeRepository.SaveChangesAsync(cancellationToken);

        return ServiceResult.Success();
    }
}
