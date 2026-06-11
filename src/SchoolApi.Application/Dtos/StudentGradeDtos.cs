namespace SchoolApi.Application.Dtos;

public sealed record StudentGradeDto(
    int EnrollmentId,
    int StudentId,
    string? StudentName,
    int CourseId,
    string? CourseTitle,
    decimal? Grade);

public sealed record CreateStudentGradeRequest(
    int StudentId,
    int CourseId,
    decimal? Grade);

public sealed record UpdateStudentGradeRequest(decimal? Grade);
