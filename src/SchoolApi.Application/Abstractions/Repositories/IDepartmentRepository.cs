using SchoolApi.Domain.Entities;

namespace SchoolApi.Application.Abstractions.Repositories;

public interface IDepartmentRepository
{
    Task<IReadOnlyList<Department>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Department?> GetByIdAsync(int id, bool trackChanges, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> HasCoursesAsync(int departmentId, CancellationToken cancellationToken = default);

    void Add(Department department);

    void Remove(Department department);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
