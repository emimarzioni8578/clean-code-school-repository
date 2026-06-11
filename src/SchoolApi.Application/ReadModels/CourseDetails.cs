namespace SchoolApi.Application.ReadModels;

public sealed record CourseDetails(
    int CourseId,
    string Title,
    int Credits,
    int DepartmentId,
    string? DepartmentName);
