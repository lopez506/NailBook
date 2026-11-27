using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NailBook.Infrastructure.Persistence;

namespace NailBook.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<NailBookDbContext>(options =>
            options
                .UseNpgsql(connectionString)
                .UseSnakeCaseNamingConvention());

        return services;
    }
}