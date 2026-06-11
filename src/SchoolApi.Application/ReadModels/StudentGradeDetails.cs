namespace SchoolApi.Application.ReadModels;

public sealed record StudentGradeDetails(
    int EnrollmentId,
    int StudentId,
    string? StudentName,
    int CourseId,
    string? CourseTitle,
    decimal? Grade);
