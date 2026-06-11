using MediatR;
using SchoolApi.Application.Abstractions.Messaging;
using SchoolApi.Application.Abstractions.Repositories;
using SchoolApi.Application.Common;
using SchoolApi.Application.Dtos;
using SchoolApi.Application.Mappers;

namespace SchoolApi.Application.Features.Departments.Commands;

public sealed record UpdateDepartmentCommand(
    int Id,
    string Name,
    decimal Budget,
    DateTime StartDate,
    int? Administrator) : ICommand<ServiceResult>;

public sealed class UpdateDepartmentCommandHandler : IRequestHandler<UpdateDepartmentCommand, ServiceResult>
{
    private readonly IDepartmentRepository _departmentRepository;

    public UpdateDepartmentCommandHandler(IDepartmentRepository departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<ServiceResult> Handle(UpdateDepartmentCommand request, CancellationToken cancellationToken)
    {
        var department = await _departmentRepository.GetByIdAsync(request.Id, trackChanges: true, cancellationToken);
        if (department is null)
        {
            return ServiceResult.NotFound($"Department with id {request.Id} was not found.");
        }

        DepartmentMapper.ApplyUpdate(department, new UpdateDepartmentRequest(
            request.Name,
            request.Budget,
            request.StartDate,
            request.Administrator));

        await _departmentRepository.SaveChangesAsync(cancellationToken);

        return ServiceResult.Success();
    }
}
