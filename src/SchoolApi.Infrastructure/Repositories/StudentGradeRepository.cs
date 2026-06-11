using Microsoft.EntityFrameworkCore;
using SchoolApi.Infrastructure.Data;
using SchoolApi.Domain.Constants;
using SchoolApi.Domain.Entities;
using SchoolApi.Application.Abstractions.Repositories;
using SchoolApi.Application.ReadModels;

namespace SchoolApi.Infrastructure.Repositories;

public sealed class StudentGradeRepository : IStudentGradeRepository
{
    private readonly SchoolContext _context;

    public StudentGradeRepository(SchoolContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<StudentGradeDetails>> GetAllDetailsAsync(CancellationToken cancellationToken = default)
    {
        return await (
            from grade in _context.Set<StudentGrade>().AsNoTracking()
            join student in _context.Set<Person>().AsNoTracking()
                on grade.StudentId equals student.PersonId
            join course in _context.Set<Course>().AsNoTracking()
                on grade.CourseId equals course.CourseId
            where student.Discriminator == PersonDiscriminators.Student
            orderby student.LastName, student.FirstName, course.Title
            select new StudentGradeDetails(
                grade.EnrollmentId,
                grade.StudentId,
                student.FirstName + " " + student.LastName,
                grade.CourseId,
                course.Title,
                grade.Grade)
        ).ToListAsync(cancellationToken);
    }

    public async Task<StudentGradeDetails?> GetDetailsByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await (
            from grade in _context.Set<StudentGrade>().AsNoTracking()
            join student in _context.Set<Person>().AsNoTracking()
                on grade.StudentId equals student.PersonId
            join course in _context.Set<Course>().AsNoTracking()
                on grade.CourseId equals course.CourseId
            where grade.EnrollmentId == id && student.Discriminator == PersonDiscriminators.Student
            select new StudentGradeDetails(
                grade.EnrollmentId,
                grade.StudentId,
                student.FirstName + " " + student.LastName,
                grade.CourseId,
                course.Title,
                grade.Grade)
        ).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<StudentGrade?> GetByIdAsync(int id, bool trackChanges, CancellationToken cancellationToken = default)
    {
        IQueryable<StudentGrade> query = _context.Set<StudentGrade>();

        if (!trackChanges)
        {
            query = query.AsNoTracking();
        }

        return await query.FirstOrDefaultAsync(
            grade => grade.EnrollmentId == id,
            cancellationToken);
    }

    public void Add(StudentGrade studentGrade)
    {
        _context.Set<StudentGrade>().Add(studentGrade);
    }

    public void Remove(StudentGrade studentGrade)
    {
        _context.Set<StudentGrade>().Remove(studentGrade);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
