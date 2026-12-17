
using Microsoft.Extensions.DependencyInjection;
using SpineWizard.Application.Interfaces.Services;
using SpineWizard.Application.Services;

namespace SpineWizard.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<IBookService, BookService>();

        return services;
    }
}
