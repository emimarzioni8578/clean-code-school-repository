using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SchoolApi.Application.Abstractions.Repositories;
using SchoolApi.Infrastructure.Data;
using SchoolApi.Infrastructure.Repositories;

namespace SchoolApi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("SchoolDb")
            ?? throw new InvalidOperationException("Connection string 'SchoolDb' was not found.");

        services.AddDbContext<SchoolContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IStudentRepository, StudentRepository>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<ICourseRepository, CourseRepository>();
        services.AddScoped<IStudentGradeRepository, StudentGradeRepository>();

        return services;
    }
}
