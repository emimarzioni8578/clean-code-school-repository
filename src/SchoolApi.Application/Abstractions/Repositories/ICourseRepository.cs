using SchoolApi.Domain.Entities;
using SchoolApi.Application.ReadModels;

namespace SchoolApi.Application.Abstractions.Repositories;

public interface ICourseRepository
{
    Task<IReadOnlyList<CourseDetails>> GetAllWithDepartmentAsync(CancellationToken cancellationToken = default);

    Task<CourseDetails?> GetDetailsByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Course?> GetByIdAsync(int id, bool trackChanges, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> HasGradesAsync(int courseId, CancellationToken cancellationToken = default);

    void Add(Course course);

    void Remove(Course course);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
