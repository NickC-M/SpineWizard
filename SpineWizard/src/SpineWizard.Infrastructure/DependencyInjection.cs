using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SpineWizard.Core.Interfaces.Repositories;
using SpineWizard.Infrastructure.Data;
using SpineWizard.Infrastructure.Repositories;

namespace SpineWizard.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IBookRepository, BookRepository>();

        return services;
    }
}