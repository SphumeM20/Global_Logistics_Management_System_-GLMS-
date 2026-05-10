using GLMS.Domain.Entities;
using GLMS.Domain.Enums;

namespace GLMS.Domain.Services.Patterns;

/// <summary>
/// GoF Strategy Pattern: each contract status has its own validation behaviour.
/// </summary>
public interface IContractValidationStrategy
{
    ContractStatus AppliesTo { get; }
    bool CanCreateServiceRequest(Contract contract);
    string FailureReason { get; }
}

public class ActiveContractValidationStrategy : IContractValidationStrategy
{
    public ContractStatus AppliesTo => ContractStatus.Active;
    public bool CanCreateServiceRequest(Contract contract) => contract.EndDate.Date >= DateTime.UtcNow.Date;
    public string FailureReason => "Service requests can only be created for active contracts that have not reached their end date.";
}

public class DraftContractValidationStrategy : IContractValidationStrategy
{
    public ContractStatus AppliesTo => ContractStatus.Draft;
    public bool CanCreateServiceRequest(Contract contract) => false;
    public string FailureReason => "The contract is still in Draft status and must be activated first.";
}

public class ExpiredContractValidationStrategy : IContractValidationStrategy
{
    public ContractStatus AppliesTo => ContractStatus.Expired;
    public bool CanCreateServiceRequest(Contract contract) => false;
    public string FailureReason => "The parent contract has expired. A new service request cannot be raised.";
}

public class OnHoldContractValidationStrategy : IContractValidationStrategy
{
    public ContractStatus AppliesTo => ContractStatus.OnHold;
    public bool CanCreateServiceRequest(Contract contract) => false;
    public string FailureReason => "The parent contract is on hold. A new service request cannot be raised.";
}

public class ContractValidationStrategyResolver
{
    private readonly IReadOnlyDictionary<ContractStatus, IContractValidationStrategy> _strategies;

    public ContractValidationStrategyResolver(IEnumerable<IContractValidationStrategy> strategies)
    {
        _strategies = strategies.ToDictionary(s => s.AppliesTo, s => s);
    }

    public IContractValidationStrategy Resolve(ContractStatus status)
    {
        if (_strategies.TryGetValue(status, out var strategy))
        {
            return strategy;
        }

        throw new InvalidOperationException($"No validation strategy has been registered for status {status}.");
    }
}
