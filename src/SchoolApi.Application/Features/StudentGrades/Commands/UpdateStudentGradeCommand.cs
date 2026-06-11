using MediatR;
using SchoolApi.Application.Abstractions.Messaging;
using SchoolApi.Application.Abstractions.Repositories;
using SchoolApi.Application.Common;
using SchoolApi.Application.Dtos;
using SchoolApi.Application.Mappers;

namespace SchoolApi.Application.Features.StudentGrades.Commands;

public sealed record UpdateStudentGradeCommand(int Id, decimal? Grade) : ICommand<ServiceResult>;

public sealed class UpdateStudentGradeCommandHandler : IRequestHandler<UpdateStudentGradeCommand, ServiceResult>
{
    private readonly IStudentGradeRepository _studentGradeRepository;

    public UpdateStudentGradeCommandHandler(IStudentGradeRepository studentGradeRepository)
    {
        _studentGradeRepository = studentGradeRepository;
    }

    public async Task<ServiceResult> Handle(UpdateStudentGradeCommand request, CancellationToken cancellationToken)
    {
        var studentGrade = await _studentGradeRepository.GetByIdAsync(request.Id, trackChanges: true, cancellationToken);
        if (studentGrade is null)
        {
            return ServiceResult.NotFound($"Student grade with id {request.Id} was not found.");
        }

        StudentGradeMapper.ApplyUpdate(studentGrade, new UpdateStudentGradeRequest(request.Grade));
        await _studentGradeRepository.SaveChangesAsync(cancellationToken);

        return ServiceResult.Success();
    }
}
