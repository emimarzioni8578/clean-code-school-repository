using SchoolApi.Domain.Entities;

namespace SchoolApi.Application.Abstractions.Repositories;

public interface IStudentRepository
{
    Task<IReadOnlyList<Person>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Person?> GetByIdAsync(int id, bool trackChanges, CancellationToken cancellationToken = default);

    Task<bool> HasGradesAsync(int studentId, CancellationToken cancellationToken = default);

    void Add(Person student);

    void Remove(Person student);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
