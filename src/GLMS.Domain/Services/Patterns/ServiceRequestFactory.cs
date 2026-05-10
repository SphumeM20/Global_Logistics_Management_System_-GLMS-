using GLMS.Domain.Entities;
using GLMS.Domain.Enums;

namespace GLMS.Domain.Services.Patterns;

/// <summary>
/// GoF Factory Method Pattern: centralises ServiceRequest creation and keeps calculations consistent.
/// </summary>
public interface IServiceRequestFactory
{
    ServiceRequest Create(Contract contract, string description, decimal costUsd, decimal usdToZarRate);
}

public class ServiceRequestFactory : IServiceRequestFactory
{
    private readonly ICurrencyCalculator _calculator;
    private readonly ContractValidationStrategyResolver _strategyResolver;

    public ServiceRequestFactory(ICurrencyCalculator calculator, ContractValidationStrategyResolver strategyResolver)
    {
        _calculator = calculator;
        _strategyResolver = strategyResolver;
    }

    public ServiceRequest Create(Contract contract, string description, decimal costUsd, decimal usdToZarRate)
    {
        var strategy = _strategyResolver.Resolve(contract.Status);
        if (!strategy.CanCreateServiceRequest(contract))
        {
            throw new InvalidOperationException(strategy.FailureReason);
        }

        return new ServiceRequest
        {
            ContractId = contract.Id,
            Description = description,
            CostUsd = costUsd,
            ExchangeRate = usdToZarRate,
            LocalCostZar = _calculator.ConvertUsdToZar(costUsd, usdToZarRate),
            Status = ServiceRequestStatus.New,
            CreatedAt = DateTime.UtcNow
        };
    }
}
