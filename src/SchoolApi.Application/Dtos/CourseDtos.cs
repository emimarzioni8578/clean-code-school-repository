namespace SchoolApi.Application.Dtos;

public sealed record CourseDto(
    int CourseId,
    string Title,
    int Credits,
    int DepartmentId,
    string? DepartmentName);

public sealed record CreateCourseRequest(
    int CourseId,
    string Title,
    int Credits,
    int DepartmentId);

public sealed record UpdateCourseRequest(
    string Title,
    int Credits,
    int DepartmentId);
