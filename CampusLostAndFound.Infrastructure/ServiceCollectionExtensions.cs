using CampusLostAndFound.Application.Interfaces.Repositories;
using CampusLostAndFound.Infrastructure.Data;
using CampusLostAndFound.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CampusLostAndFound.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("LostAndFound")
            ?? "Data Source=./data/lostandfound.db";

        services.AddDbContext<LostAndFoundDbContext>(options =>
            options.UseSqlite(connectionString, sqliteOptions =>
                sqliteOptions.MigrationsAssembly(typeof(LostAndFoundDbContext).Assembly.FullName)));

        services.AddScoped<IItemRepository, ItemRepository>();
        services.AddScoped<IClaimRepository, ClaimRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IAuditRepository, AuditRepository>();
        services.AddScoped<IUserProfileRepository, UserProfileRepository>();
        services.AddScoped<IFeedbackRepository, FeedbackRepository>();

        return services;
    }
}
