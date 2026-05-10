using GLMS.Domain.Enums;

namespace GLMS.Domain.Dtos;

public record ServiceRequestDto(
    int Id,
    int ContractId,
    string ContractReference,
    string Description,
    decimal CostUsd,
    decimal ExchangeRate,
    decimal LocalCostZar,
    ServiceRequestStatus Status,
    DateTime CreatedAt);

public record CreateServiceRequestRequest(int ContractId, string Description, decimal CostUsd);

public record CurrencyRateDto(string FromCurrency, string ToCurrency, decimal Rate);
