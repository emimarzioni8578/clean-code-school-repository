using MediatR;
using SchoolApi.Application.Abstractions.Messaging;
using SchoolApi.Application.Abstractions.Repositories;
using SchoolApi.Application.Common;
using SchoolApi.Application.Dtos;
using SchoolApi.Application.Mappers;

namespace SchoolApi.Application.Features.StudentGrades.Commands;

public sealed record CreateStudentGradeCommand(
    int StudentId,
    int CourseId,
    decimal? Grade) : ICommand<ServiceResult<StudentGradeDto>>;

public sealed class CreateStudentGradeCommandHandler : IRequestHandler<CreateStudentGradeCommand, ServiceResult<StudentGradeDto>>
{
    private readonly IStudentGradeRepository _studentGradeRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly ICourseRepository _courseRepository;

    public CreateStudentGradeCommandHandler(
        IStudentGradeRepository studentGradeRepository,
        IStudentRepository studentRepository,
        ICourseRepository courseRepository)
    {
        _studentGradeRepository = studentGradeRepository;
        _studentRepository = studentRepository;
        _courseRepository = courseRepository;
    }

    public async Task<ServiceResult<StudentGradeDto>> Handle(CreateStudentGradeCommand request, CancellationToken cancellationToken)
    {
        var studentExists = await _studentRepository.GetByIdAsync(request.StudentId, trackChanges: false, cancellationToken) is not null;
        if (!studentExists)
        {
            return ServiceResult<StudentGradeDto>.Validation("Student does not exist.");
        }

        var courseExists = await _courseRepository.ExistsAsync(request.CourseId, cancellationToken);
        if (!courseExists)
        {
            return ServiceResult<StudentGradeDto>.Validation("Course does not exist.");
        }

        var studentGrade = StudentGradeMapper.ToEntity(new CreateStudentGradeRequest(
            request.StudentId,
            request.CourseId,
            request.Grade));

        _studentGradeRepository.Add(studentGrade);
        await _studentGradeRepository.SaveChangesAsync(cancellationToken);

        var createdGrade = await _studentGradeRepository.GetDetailsByIdAsync(studentGrade.EnrollmentId, cancellationToken);
        return ServiceResult<StudentGradeDto>.Success(StudentGradeMapper.ToDto(createdGrade!));
    }
}
