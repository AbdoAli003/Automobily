using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Automobily.Data;

public static class AutomobilyDbContextExtensions
{
    /// <summary>
    /// Adds AutomobilyDbContext to the specified IServiceCollection. Uses the Sqlite database provider.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="relativePath">Default is ".."</param>
    /// <param name="databaseName">Default is "Automobly.db"</param>
    /// <returns>An IServiceCollection that can be used to add more services.</returns>
    /// 
    public static IServiceCollection AddAutomobilyDbContext(
        this IServiceCollection services, // The type to extend
        string relativePath = "..",
        string databaseName = "Automobily.db")
    {
        string path = Path.Combine(relativePath, databaseName);
        path = Path.GetFullPath(path);
        AutomobilyDbContextLogger.WriteLine($"Database path: {path}");

        if (!File.Exists(path))
        {
            throw new FileNotFoundException(message: $"Database file not found at path: {path}", fileName: path);
        }
        services.AddDbContext<AutomobilyDbContext>(options =>
        {
            options.UseSqlite($"Data Source={path}");

            options.LogTo(AutomobilyDbContextLogger.WriteLine,
             new[] { Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuted });
        },

        contextLifetime: ServiceLifetime.Scoped
        );
        return services;
    }
}