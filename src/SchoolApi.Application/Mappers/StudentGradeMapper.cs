using SchoolApi.Application.Dtos;
using SchoolApi.Domain.Entities;
using SchoolApi.Application.ReadModels;

namespace SchoolApi.Application.Mappers;

public static class StudentGradeMapper
{
    public static StudentGradeDto ToDto(StudentGrade entity, string? studentName = null, string? courseTitle = null)
    {
        return new StudentGradeDto(
            entity.EnrollmentId,
            entity.StudentId,
            studentName,
            entity.CourseId,
            courseTitle,
            entity.Grade);
    }

    public static StudentGradeDto ToDto(StudentGradeDetails details)
    {
        return new StudentGradeDto(
            details.EnrollmentId,
            details.StudentId,
            details.StudentName,
            details.CourseId,
            details.CourseTitle,
            details.Grade);
    }

    public static StudentGrade ToEntity(CreateStudentGradeRequest request)
    {
        return new StudentGrade
        {
            StudentId = request.StudentId,
            CourseId = request.CourseId,
            Grade = request.Grade
        };
    }

    public static void ApplyUpdate(StudentGrade entity, UpdateStudentGradeRequest request)
    {
        entity.Grade = request.Grade;
    }
}
