using FluentValidation;
using SchoolApi.Application.Features.Departments.Commands;
using SchoolApi.Application.Features.Departments.Queries;

namespace SchoolApi.Application.Features.Departments.Validators;

public sealed class GetDepartmentByIdQueryValidator : AbstractValidator<GetDepartmentByIdQuery>
{
    public GetDepartmentByIdQueryValidator()
    {
        RuleFor(query => query.Id)
            .GreaterThan(0)
            .WithMessage("Id must be greater than zero.");
    }
}

public sealed class CreateDepartmentCommandValidator : AbstractValidator<CreateDepartmentCommand>
{
    public CreateDepartmentCommandValidator()
    {
        RuleFor(command => command.DepartmentId)
            .GreaterThan(0)
            .WithMessage("DepartmentId must be greater than zero.");

        RuleFor(command => command.Name)
            .NotEmpty()
            .WithMessage("Name is required.");

        RuleFor(command => command.Budget)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Budget cannot be negative.");

        RuleFor(command => command.StartDate)
            .NotEmpty()
            .WithMessage("StartDate is required.");
    }
}

public sealed class UpdateDepartmentCommandValidator : AbstractValidator<UpdateDepartmentCommand>
{
    public UpdateDepartmentCommandValidator()
    {
        RuleFor(command => command.Id)
            .GreaterThan(0)
            .WithMessage("Id must be greater than zero.");

        RuleFor(command => command.Name)
            .NotEmpty()
            .WithMessage("Name is required.");

        RuleFor(command => command.Budget)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Budget cannot be negative.");

        RuleFor(command => command.StartDate)
            .NotEmpty()
            .WithMessage("StartDate is required.");
    }
}

public sealed class DeleteDepartmentCommandValidator : AbstractValidator<DeleteDepartmentCommand>
{
    public DeleteDepartmentCommandValidator()
    {
        RuleFor(command => command.Id)
            .GreaterThan(0)
            .WithMessage("Id must be greater than zero.");
    }
}
