using System.ComponentModel.DataAnnotations;
using GLMS.Domain.Enums;

namespace GLMS.Domain.Entities;

public class Contract
{
    public int Id { get; set; }

    [Required]
    public int ClientId { get; set; }

    public Client? Client { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    [Required]
    public ContractStatus Status { get; set; } = ContractStatus.Draft;

    [Required, StringLength(100)]
    public string ServiceLevel { get; set; } = string.Empty;

    [StringLength(255)]
    public string? SignedAgreementFileName { get; set; }

    [StringLength(1000)]
    public string? SignedAgreementPath { get; set; }

    public ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();
}
