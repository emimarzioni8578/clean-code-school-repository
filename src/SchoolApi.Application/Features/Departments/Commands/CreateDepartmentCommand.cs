using MediatR;
using SchoolApi.Application.Abstractions.Messaging;
using SchoolApi.Application.Abstractions.Repositories;
using SchoolApi.Application.Common;
using SchoolApi.Application.Dtos;
using SchoolApi.Application.Mappers;

namespace SchoolApi.Application.Features.Departments.Commands;

public sealed record CreateDepartmentCommand(
    int DepartmentId,
    string Name,
    decimal Budget,
    DateTime StartDate,
    int? Administrator) : ICommand<ServiceResult<DepartmentDto>>;

public sealed class CreateDepartmentCommandHandler : IRequestHandler<CreateDepartmentCommand, ServiceResult<DepartmentDto>>
{
    private readonly IDepartmentRepository _departmentRepository;

    public CreateDepartmentCommandHandler(IDepartmentRepository departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<ServiceResult<DepartmentDto>> Handle(CreateDepartmentCommand request, CancellationToken cancellationToken)
    {
        var exists = await _departmentRepository.ExistsAsync(request.DepartmentId, cancellationToken);
        if (exists)
        {
            return ServiceResult<DepartmentDto>.Conflict("A department with this id already exists.");
        }

        var department = DepartmentMapper.ToEntity(new CreateDepartmentRequest(
            request.DepartmentId,
            request.Name,
            request.Budget,
            request.StartDate,
            request.Administrator));

        _departmentRepository.Add(department);
        await _departmentRepository.SaveChangesAsync(cancellationToken);

        return ServiceResult<DepartmentDto>.Success(DepartmentMapper.ToDto(department));
    }
}
