using GLMS.Domain.Enums;

namespace GLMS.Domain.Dtos;

public record ContractDto(
    int Id,
    int ClientId,
    string ClientName,
    DateTime StartDate,
    DateTime EndDate,
    ContractStatus Status,
    string ServiceLevel,
    string? SignedAgreementFileName);

public record CreateContractRequest(
    int ClientId,
    DateTime StartDate,
    DateTime EndDate,
    ContractStatus Status,
    string ServiceLevel);

public record UpdateContractStatusRequest(ContractStatus Status);
