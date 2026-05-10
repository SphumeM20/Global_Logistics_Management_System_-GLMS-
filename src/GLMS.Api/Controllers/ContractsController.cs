using GLMS.Api.Data;
using GLMS.Api.Services;
using GLMS.Domain.Dtos;
using GLMS.Domain.Entities;
using GLMS.Domain.Enums;
using GLMS.Domain.Services;
using GLMS.Domain.Services.Patterns;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GLMS.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ContractsController : ControllerBase
{
    private readonly GlmsDbContext _db;
    private readonly IFileValidationService _fileValidationService;
    private readonly IFileStorageService _fileStorageService;
    private readonly ContractStatusNotifier _statusNotifier;

    public ContractsController(
        GlmsDbContext db,
        IFileValidationService fileValidationService,
        IFileStorageService fileStorageService,
        ContractStatusNotifier statusNotifier)
    {
        _db = db;
        _fileValidationService = fileValidationService;
        _fileStorageService = fileStorageService;
        _statusNotifier = statusNotifier;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ContractDto>>> GetContracts(
        [FromQuery] ContractStatus? status,
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate)
    {
        var query = _db.Contracts.Include(c => c.Client).AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(c => c.Status == status.Value);
        }

        if (startDate.HasValue)
        {
            query = query.Where(c => c.StartDate >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(c => c.EndDate <= endDate.Value);
        }

        var result = await query
            .OrderByDescending(c => c.StartDate)
            .Select(c => new ContractDto(
                c.Id,
                c.ClientId,
                c.Client != null ? c.Client.Name : "Unknown Client",
                c.StartDate,
                c.EndDate,
                c.Status,
                c.ServiceLevel,
                c.SignedAgreementFileName))
            .ToListAsync();

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ContractDto>> GetContract(int id)
    {
        var contract = await _db.Contracts.Include(c => c.Client).FirstOrDefaultAsync(c => c.Id == id);
        if (contract == null)
        {
            return NotFound();
        }

        return new ContractDto(
            contract.Id,
            contract.ClientId,
            contract.Client?.Name ?? "Unknown Client",
            contract.StartDate,
            contract.EndDate,
            contract.Status,
            contract.ServiceLevel,
            contract.SignedAgreementFileName);
    }

    [HttpPost]
    [RequestSizeLimit(10_000_000)]
    public async Task<ActionResult<ContractDto>> CreateContract([FromForm] CreateContractForm request, CancellationToken cancellationToken)
    {
        var clientExists = await _db.Clients.AnyAsync(c => c.Id == request.ClientId, cancellationToken);
        if (!clientExists)
        {
            return BadRequest("The selected client does not exist.");
        }

        string? fileName = null;
        string? fullPath = null;

        if (request.SignedAgreement != null && request.SignedAgreement.Length > 0)
        {
            _fileValidationService.ValidateSignedAgreement(request.SignedAgreement.FileName, request.SignedAgreement.ContentType);
            var storedFile = await _fileStorageService.SaveContractAgreementAsync(request.SignedAgreement, cancellationToken);
            fileName = storedFile.FileName;
            fullPath = storedFile.FullPath;
        }

        var contract = new Contract
        {
            ClientId = request.ClientId,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Status = request.Status,
            ServiceLevel = request.ServiceLevel,
            SignedAgreementFileName = fileName,
            SignedAgreementPath = fullPath
        };

        _db.Contracts.Add(contract);
        await _db.SaveChangesAsync(cancellationToken);

        var dto = new ContractDto(contract.Id, contract.ClientId, string.Empty, contract.StartDate, contract.EndDate, contract.Status, contract.ServiceLevel, contract.SignedAgreementFileName);
        return CreatedAtAction(nameof(GetContract), new { id = contract.Id }, dto);
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, UpdateContractStatusRequest request, CancellationToken cancellationToken)
    {
        var contract = await _db.Contracts.FindAsync([id], cancellationToken);
        if (contract == null)
        {
            return NotFound();
        }

        var oldStatus = contract.Status.ToString();
        contract.Status = request.Status;
        await _db.SaveChangesAsync(cancellationToken);
        await _statusNotifier.NotifyAsync(contract, oldStatus, contract.Status.ToString(), cancellationToken);

        return NoContent();
    }

    [HttpGet("{id:int}/agreement")]
    public async Task<IActionResult> DownloadAgreement(int id)
    {
        var contract = await _db.Contracts.FindAsync(id);
        if (contract?.SignedAgreementPath == null || !System.IO.File.Exists(contract.SignedAgreementPath))
        {
            return NotFound("No signed agreement is available for this contract.");
        }

        var fileName = contract.SignedAgreementFileName ?? $"contract-{id}-agreement.pdf";
        return PhysicalFile(contract.SignedAgreementPath, "application/pdf", fileName);
    }
}

public class CreateContractForm
{
    public int ClientId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public ContractStatus Status { get; set; } = ContractStatus.Draft;
    public string ServiceLevel { get; set; } = string.Empty;
    public IFormFile? SignedAgreement { get; set; }
}
