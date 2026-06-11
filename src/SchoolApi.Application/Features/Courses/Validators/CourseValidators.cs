using FluentValidation;
using SchoolApi.Application.Features.Courses.Commands;
using SchoolApi.Application.Features.Courses.Queries;

namespace SchoolApi.Application.Features.Courses.Validators;

public sealed class GetCourseByIdQueryValidator : AbstractValidator<GetCourseByIdQuery>
{
    public GetCourseByIdQueryValidator()
    {
        RuleFor(query => query.Id)
            .GreaterThan(0)
            .WithMessage("Id must be greater than zero.");
    }
}

public sealed class CreateCourseCommandValidator : AbstractValidator<CreateCourseCommand>
{
    public CreateCourseCommandValidator()
    {
        RuleFor(command => command.CourseId)
            .GreaterThan(0)
            .WithMessage("CourseId must be greater than zero.");

        RuleFor(command => command.Title)
            .NotEmpty()
            .WithMessage("Title is required.");

        RuleFor(command => command.Credits)
            .GreaterThan(0)
            .WithMessage("Credits must be greater than zero.");

        RuleFor(command => command.DepartmentId)
            .GreaterThan(0)
            .WithMessage("DepartmentId must be greater than zero.");
    }
}

public sealed class UpdateCourseCommandValidator : AbstractValidator<UpdateCourseCommand>
{
    public UpdateCourseCommandValidator()
    {
        RuleFor(command => command.Id)
            .GreaterThan(0)
            .WithMessage("Id must be greater than zero.");

        RuleFor(command => command.Title)
            .NotEmpty()
            .WithMessage("Title is required.");

        RuleFor(command => command.Credits)
            .GreaterThan(0)
            .WithMessage("Credits must be greater than zero.");

        RuleFor(command => command.DepartmentId)
            .GreaterThan(0)
            .WithMessage("DepartmentId must be greater than zero.");
    }
}

public sealed class DeleteCourseCommandValidator : AbstractValidator<DeleteCourseCommand>
{
    public DeleteCourseCommandValidator()
    {
        RuleFor(command => command.Id)
            .GreaterThan(0)
            .WithMessage("Id must be greater than zero.");
    }
}
