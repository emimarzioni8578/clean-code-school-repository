using Microsoft.EntityFrameworkCore;
using SchoolApi.Infrastructure.Data;
using SchoolApi.Domain.Entities;
using SchoolApi.Application.Abstractions.Repositories;
using SchoolApi.Application.ReadModels;

namespace SchoolApi.Infrastructure.Repositories;

public sealed class CourseRepository : ICourseRepository
{
    private readonly SchoolContext _context;

    public CourseRepository(SchoolContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<CourseDetails>> GetAllWithDepartmentAsync(CancellationToken cancellationToken = default)
    {
        return await (
            from course in _context.Set<Course>().AsNoTracking()
            join department in _context.Set<Department>().AsNoTracking()
                on course.DepartmentId equals department.DepartmentId
            orderby course.Title
            select new CourseDetails(
                course.CourseId,
                course.Title,
                course.Credits,
                course.DepartmentId,
                department.Name)
        ).ToListAsync(cancellationToken);
    }

    public async Task<CourseDetails?> GetDetailsByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await (
            from course in _context.Set<Course>().AsNoTracking()
            join department in _context.Set<Department>().AsNoTracking()
                on course.DepartmentId equals department.DepartmentId
            where course.CourseId == id
            select new CourseDetails(
                course.CourseId,
                course.Title,
                course.Credits,
                course.DepartmentId,
                department.Name)
        ).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Course?> GetByIdAsync(int id, bool trackChanges, CancellationToken cancellationToken = default)
    {
        IQueryable<Course> query = _context.Set<Course>();

        if (!trackChanges)
        {
            query = query.AsNoTracking();
        }

        return await query.FirstOrDefaultAsync(course => course.CourseId == id, cancellationToken);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Course>()
            .AnyAsync(course => course.CourseId == id, cancellationToken);
    }

    public async Task<bool> HasGradesAsync(int courseId, CancellationToken cancellationToken = default)
    {
        return await _context.Set<StudentGrade>()
            .AnyAsync(grade => grade.CourseId == courseId, cancellationToken);
    }

    public void Add(Course course)
    {
        _context.Set<Course>().Add(course);
    }

    public void Remove(Course course)
    {
        _context.Set<Course>().Remove(course);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
