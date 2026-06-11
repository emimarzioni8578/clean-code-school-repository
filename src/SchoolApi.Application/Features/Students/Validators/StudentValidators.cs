using FluentValidation;
using SchoolApi.Application.Features.Students.Commands;
using SchoolApi.Application.Features.Students.Queries;

namespace SchoolApi.Application.Features.Students.Validators;

public sealed class GetStudentByIdQueryValidator : AbstractValidator<GetStudentByIdQuery>
{
    public GetStudentByIdQueryValidator()
    {
        RuleFor(query => query.Id)
            .GreaterThan(0)
            .WithMessage("Id must be greater than zero.");
    }
}

public sealed class CreateStudentCommandValidator : AbstractValidator<CreateStudentCommand>
{
    public CreateStudentCommandValidator()
    {
        RuleFor(command => command.FirstName)
            .NotEmpty()
            .WithMessage("FirstName is required.");

        RuleFor(command => command.LastName)
            .NotEmpty()
            .WithMessage("LastName is required.");

        RuleFor(command => command.EnrollmentDate)
            .NotEmpty()
            .WithMessage("EnrollmentDate is required.");
    }
}

public sealed class UpdateStudentCommandValidator : AbstractValidator<UpdateStudentCommand>
{
    public UpdateStudentCommandValidator()
    {
        RuleFor(command => command.Id)
            .GreaterThan(0)
            .WithMessage("Id must be greater than zero.");

        RuleFor(command => command.FirstName)
            .NotEmpty()
            .WithMessage("FirstName is required.");

        RuleFor(command => command.LastName)
            .NotEmpty()
            .WithMessage("LastName is required.");

        RuleFor(command => command.EnrollmentDate)
            .NotEmpty()
            .WithMessage("EnrollmentDate is required.");
    }
}

public sealed class DeleteStudentCommandValidator : AbstractValidator<DeleteStudentCommand>
{
    public DeleteStudentCommandValidator()
    {
        RuleFor(command => command.Id)
            .GreaterThan(0)
            .WithMessage("Id must be greater than zero.");
    }
}
