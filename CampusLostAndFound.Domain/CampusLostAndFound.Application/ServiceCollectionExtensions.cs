using CampusLostAndFound.Application.Interfaces.Services;
using CampusLostAndFound.Application.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace CampusLostAndFound.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IItemService, ItemService>();
        services.AddScoped<IClaimService, ClaimService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<IFeedbackService, FeedbackService>();

        services.AddValidatorsFromAssembly(typeof(ServiceCollectionExtensions).Assembly);

        return services;
    }
}
