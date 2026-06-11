using SchoolApi.Application.Dtos;
using SchoolApi.Domain.Entities;

namespace SchoolApi.Application.Mappers;

public static class DepartmentMapper
{
    public static DepartmentDto ToDto(Department entity)
    {
        return new DepartmentDto(
            entity.DepartmentId,
            entity.Name,
            entity.Budget,
            entity.StartDate,
            entity.Administrator);
    }

    public static Department ToEntity(CreateDepartmentRequest request)
    {
        return new Department
        {
            DepartmentId = request.DepartmentId,
            Name = request.Name.Trim(),
            Budget = request.Budget,
            StartDate = request.StartDate,
            Administrator = request.Administrator
        };
    }

    public static void ApplyUpdate(Department entity, UpdateDepartmentRequest request)
    {
        entity.Name = request.Name.Trim();
        entity.Budget = request.Budget;
        entity.StartDate = request.StartDate;
        entity.Administrator = request.Administrator;
    }
}
