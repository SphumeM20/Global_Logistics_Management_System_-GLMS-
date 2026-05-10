using GLMS.Domain.Enums;
using GLMS.Domain.Services.Patterns;
using Microsoft.Extensions.DependencyInjection;

namespace GLMS.Domain.Services;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddGlmsDomainServices(this IServiceCollection services)
    {
        services.AddScoped<ICurrencyCalculator, CurrencyCalculator>();
        services.AddScoped<IFileValidationService, FileValidationService>();

        services.AddScoped<IContractValidationStrategy, ActiveContractValidationStrategy>();
        services.AddScoped<IContractValidationStrategy, DraftContractValidationStrategy>();
        services.AddScoped<IContractValidationStrategy, ExpiredContractValidationStrategy>();
        services.AddScoped<IContractValidationStrategy, OnHoldContractValidationStrategy>();
        services.AddScoped<ContractValidationStrategyResolver>();
        services.AddScoped<IServiceRequestFactory, ServiceRequestFactory>();

        services.AddScoped<IContractStatusObserver, AuditLogContractStatusObserver>();
        services.AddScoped<IContractStatusObserver, ComplianceContractStatusObserver>();
        services.AddScoped<ContractStatusNotifier>();

        return services;
    }
}
