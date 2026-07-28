using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using TripPlannerApp.Domain.Options;
using TripPlannerApp.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace TripPlannerApp.Infrastructure.Extensions;


public static class DatabaseExtension
{
    public static IServiceCollection AddDatabase(this IServiceCollection services)
    {

        services.AddDbContextPool<ApplicationContext>((provider, options) =>
        {
            var conn = provider.GetRequiredService<IOptions<ConnectionStringSettings>>().Value.PostgresConnectionString;
            if (string.IsNullOrEmpty(conn))
            {
                throw new InvalidOperationException("Postgres connection string is not configured.");
            }

            options.UseNpgsql(conn, npgsqlOptions =>
            {
                npgsqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(10),
                    errorCodesToAdd: null);
                npgsqlOptions.CommandTimeout(60); // Set command timeout to 60 seconds
            });
        });


        return services;

    }

}


