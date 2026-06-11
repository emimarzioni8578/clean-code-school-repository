namespace SchoolApi.Application.Dtos;

public sealed record StudentDto(
    int PersonId,
    string FirstName,
    string LastName,
    DateTime? EnrollmentDate);

public sealed record CreateStudentRequest(
    string FirstName,
    string LastName,
    DateTime EnrollmentDate);

public sealed record UpdateStudentRequest(
    string FirstName,
    string LastName,
    DateTime EnrollmentDate);
