using Microsoft.EntityFrameworkCore;
using SchoolApi.Infrastructure.Data;
using SchoolApi.Domain.Constants;
using SchoolApi.Domain.Entities;
using SchoolApi.Application.Abstractions.Repositories;

namespace SchoolApi.Infrastructure.Repositories;

public sealed class StudentRepository : IStudentRepository
{
    private readonly SchoolContext _context;

    public StudentRepository(SchoolContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Person>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<Person>()
            .AsNoTracking()
            .Where(person => person.Discriminator == PersonDiscriminators.Student)
            .OrderBy(person => person.LastName)
            .ThenBy(person => person.FirstName)
            .ToListAsync(cancellationToken);
    }

    public async Task<Person?> GetByIdAsync(int id, bool trackChanges, CancellationToken cancellationToken = default)
    {
        IQueryable<Person> query = _context.Set<Person>();

        if (!trackChanges)
        {
            query = query.AsNoTracking();
        }

        return await query.FirstOrDefaultAsync(
            person => person.PersonId == id && person.Discriminator == PersonDiscriminators.Student,
            cancellationToken);
    }

    public async Task<bool> HasGradesAsync(int studentId, CancellationToken cancellationToken = default)
    {
        return await _context.Set<StudentGrade>()
            .AnyAsync(grade => grade.StudentId == studentId, cancellationToken);
    }

    public void Add(Person student)
    {
        _context.Set<Person>().Add(student);
    }

    public void Remove(Person student)
    {
        _context.Set<Person>().Remove(student);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
