using System.ComponentModel.DataAnnotations;
using GLMS.Domain.Enums;

namespace GLMS.Domain.Entities;

public class ServiceRequest
{
    public int Id { get; set; }

    [Required]
    public int ContractId { get; set; }

    public Contract? Contract { get; set; }

    [Required, StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 999999999)]
    public decimal CostUsd { get; set; }

    [Range(0.01, 999999999)]
    public decimal ExchangeRate { get; set; }

    [Range(0.01, 999999999)]
    public decimal LocalCostZar { get; set; }

    public ServiceRequestStatus Status { get; set; } = ServiceRequestStatus.New;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
