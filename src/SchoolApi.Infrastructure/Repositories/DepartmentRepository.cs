using Microsoft.EntityFrameworkCore;
using SchoolApi.Infrastructure.Data;
using SchoolApi.Domain.Entities;
using SchoolApi.Application.Abstractions.Repositories;

namespace SchoolApi.Infrastructure.Repositories;

public sealed class DepartmentRepository : IDepartmentRepository
{
    private readonly SchoolContext _context;

    public DepartmentRepository(SchoolContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Department>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<Department>()
            .AsNoTracking()
            .OrderBy(department => department.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Department?> GetByIdAsync(int id, bool trackChanges, CancellationToken cancellationToken = default)
    {
        IQueryable<Department> query = _context.Set<Department>();

        if (!trackChanges)
        {
            query = query.AsNoTracking();
        }

        return await query.FirstOrDefaultAsync(
            department => department.DepartmentId == id,
            cancellationToken);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Department>()
            .AnyAsync(department => department.DepartmentId == id, cancellationToken);
    }

    public async Task<bool> HasCoursesAsync(int departmentId, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Course>()
            .AnyAsync(course => course.DepartmentId == departmentId, cancellationToken);
    }

    public void Add(Department department)
    {
        _context.Set<Department>().Add(department);
    }

    public void Remove(Department department)
    {
        _context.Set<Department>().Remove(department);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
