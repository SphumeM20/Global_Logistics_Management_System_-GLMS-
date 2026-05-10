using GLMS.Domain.Entities;

namespace GLMS.Domain.Services.Patterns;

/// <summary>
/// GoF Observer Pattern: status change observers can react without coupling the controller to email/compliance logic.
/// </summary>
public interface IContractStatusObserver
{
    Task OnStatusChangedAsync(Contract contract, string oldStatus, string newStatus, CancellationToken cancellationToken = default);
}

public class AuditLogContractStatusObserver : IContractStatusObserver
{
    public Task OnStatusChangedAsync(Contract contract, string oldStatus, string newStatus, CancellationToken cancellationToken = default)
    {
        Console.WriteLine($"AUDIT: Contract {contract.Id} status changed from {oldStatus} to {newStatus} at {DateTime.UtcNow:u}");
        return Task.CompletedTask;
    }
}

public class ComplianceContractStatusObserver : IContractStatusObserver
{
    public Task OnStatusChangedAsync(Contract contract, string oldStatus, string newStatus, CancellationToken cancellationToken = default)
    {
        if (newStatus.Equals("Expired", StringComparison.OrdinalIgnoreCase) || newStatus.Equals("OnHold", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine($"COMPLIANCE: Contract {contract.Id} requires review because status is {newStatus}.");
        }

        return Task.CompletedTask;
    }
}

public class ContractStatusNotifier
{
    private readonly IEnumerable<IContractStatusObserver> _observers;

    public ContractStatusNotifier(IEnumerable<IContractStatusObserver> observers)
    {
        _observers = observers;
    }

    public async Task NotifyAsync(Contract contract, string oldStatus, string newStatus, CancellationToken cancellationToken = default)
    {
        foreach (var observer in _observers)
        {
            await observer.OnStatusChangedAsync(contract, oldStatus, newStatus, cancellationToken);
        }
    }
}
