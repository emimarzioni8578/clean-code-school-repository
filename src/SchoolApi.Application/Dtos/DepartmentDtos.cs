namespace SchoolApi.Application.Dtos;

public sealed record DepartmentDto(
    int DepartmentId,
    string Name,
    decimal Budget,
    DateTime StartDate,
    int? Administrator);

public sealed record CreateDepartmentRequest(
    int DepartmentId,
    string Name,
    decimal Budget,
    DateTime StartDate,
    int? Administrator);

public sealed record UpdateDepartmentRequest(
    string Name,
    decimal Budget,
    DateTime StartDate,
    int? Administrator);
