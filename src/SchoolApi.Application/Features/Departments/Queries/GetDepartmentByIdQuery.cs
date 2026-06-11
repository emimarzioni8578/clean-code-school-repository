using MediatR;
using SchoolApi.Application.Abstractions.Messaging;
using SchoolApi.Application.Abstractions.Repositories;
using SchoolApi.Application.Common;
using SchoolApi.Application.Dtos;
using SchoolApi.Application.Mappers;

namespace SchoolApi.Application.Features.Departments.Queries;

public sealed record GetDepartmentByIdQuery(int Id) : IQuery<ServiceResult<DepartmentDto>>;

public sealed class GetDepartmentByIdQueryHandler : IRequestHandler<GetDepartmentByIdQuery, ServiceResult<DepartmentDto>>
{
    private readonly IDepartmentRepository _departmentRepository;

    public GetDepartmentByIdQueryHandler(IDepartmentRepository departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<ServiceResult<DepartmentDto>> Handle(GetDepartmentByIdQuery request, CancellationToken cancellationToken)
    {
        var department = await _departmentRepository.GetByIdAsync(request.Id, trackChanges: false, cancellationToken);

        return department is null
            ? ServiceResult<DepartmentDto>.NotFound($"Department with id {request.Id} was not found.")
            : ServiceResult<DepartmentDto>.Success(DepartmentMapper.ToDto(department));
    }
}
