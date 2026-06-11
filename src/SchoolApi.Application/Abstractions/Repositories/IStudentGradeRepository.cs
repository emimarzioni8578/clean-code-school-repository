using SchoolApi.Domain.Entities;
using SchoolApi.Application.ReadModels;

namespace SchoolApi.Application.Abstractions.Repositories;

public interface IStudentGradeRepository
{
    Task<IReadOnlyList<StudentGradeDetails>> GetAllDetailsAsync(CancellationToken cancellationToken = default);

    Task<StudentGradeDetails?> GetDetailsByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<StudentGrade?> GetByIdAsync(int id, bool trackChanges, CancellationToken cancellationToken = default);

    void Add(StudentGrade studentGrade);

    void Remove(StudentGrade studentGrade);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
