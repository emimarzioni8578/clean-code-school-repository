using FluentValidation;
using SchoolApi.Application.Features.StudentGrades.Commands;
using SchoolApi.Application.Features.StudentGrades.Queries;

namespace SchoolApi.Application.Features.StudentGrades.Validators;

public sealed class GetStudentGradeByIdQueryValidator : AbstractValidator<GetStudentGradeByIdQuery>
{
    public GetStudentGradeByIdQueryValidator()
    {
        RuleFor(query => query.Id)
            .GreaterThan(0)
            .WithMessage("Id must be greater than zero.");
    }
}

public sealed class CreateStudentGradeCommandValidator : AbstractValidator<CreateStudentGradeCommand>
{
    public CreateStudentGradeCommandValidator()
    {
        RuleFor(command => command.StudentId)
            .GreaterThan(0)
            .WithMessage("StudentId must be greater than zero.");

        RuleFor(command => command.CourseId)
            .GreaterThan(0)
            .WithMessage("CourseId must be greater than zero.");

        RuleFor(command => command.Grade)
            .InclusiveBetween(0m, 4m)
            .When(command => command.Grade.HasValue)
            .WithMessage("Grade must be between 0 and 4.");
    }
}

public sealed class UpdateStudentGradeCommandValidator : AbstractValidator<UpdateStudentGradeCommand>
{
    public UpdateStudentGradeCommandValidator()
    {
        RuleFor(command => command.Id)
            .GreaterThan(0)
            .WithMessage("Id must be greater than zero.");

        RuleFor(command => command.Grade)
            .InclusiveBetween(0m, 4m)
            .When(command => command.Grade.HasValue)
            .WithMessage("Grade must be between 0 and 4.");
    }
}

public sealed class DeleteStudentGradeCommandValidator : AbstractValidator<DeleteStudentGradeCommand>
{
    public DeleteStudentGradeCommandValidator()
    {
        RuleFor(command => command.Id)
            .GreaterThan(0)
            .WithMessage("Id must be greater than zero.");
    }
}
