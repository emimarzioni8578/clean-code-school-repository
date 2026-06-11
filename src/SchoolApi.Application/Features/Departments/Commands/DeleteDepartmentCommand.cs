using MediatR;
using SchoolApi.Application.Abstractions.Messaging;
using SchoolApi.Application.Abstractions.Repositories;
using SchoolApi.Application.Common;

namespace SchoolApi.Application.Features.Departments.Commands;

public sealed record DeleteDepartmentCommand(int Id) : ICommand<ServiceResult>;

public sealed class DeleteDepartmentCommandHandler : IRequestHandler<DeleteDepartmentCommand, ServiceResult>
{
    private readonly IDepartmentRepository _departmentRepository;

    public DeleteDepartmentCommandHandler(IDepartmentRepository departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<ServiceResult> Handle(DeleteDepartmentCommand request, CancellationToken cancellationToken)
    {
        var department = await _departmentRepository.GetByIdAsync(request.Id, trackChanges: true, cancellationToken);
        if (department is null)
        {
            return ServiceResult.NotFound($"Department with id {request.Id} was not found.");
        }

        var hasCourses = await _departmentRepository.HasCoursesAsync(request.Id, cancellationToken);
        if (hasCourses)
        {
            return ServiceResult.Conflict("Cannot delete the department because it has courses assigned.");
        }

        _departmentRepository.Remove(department);
        await _departmentRepository.SaveChangesAsync(cancellationToken);

        return ServiceResult.Success();
    }
}
