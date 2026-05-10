using GLMS.Api.Data;
using GLMS.Api.Services;
using GLMS.Domain.Dtos;
using GLMS.Domain.Services.Patterns;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GLMS.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ServiceRequestsController : ControllerBase
{
    private readonly GlmsDbContext _db;
    private readonly ICurrencyRateProvider _currencyRateProvider;
    private readonly IServiceRequestFactory _serviceRequestFactory;

    public ServiceRequestsController(
        GlmsDbContext db,
        ICurrencyRateProvider currencyRateProvider,
        IServiceRequestFactory serviceRequestFactory)
    {
        _db = db;
        _currencyRateProvider = currencyRateProvider;
        _serviceRequestFactory = serviceRequestFactory;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ServiceRequestDto>>> GetServiceRequests([FromQuery] int? contractId)
    {
        var query = _db.ServiceRequests.Include(r => r.Contract).AsQueryable();
        if (contractId.HasValue)
        {
            query = query.Where(r => r.ContractId == contractId.Value);
        }

        var result = await query
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ServiceRequestDto(
                r.Id,
                r.ContractId,
                $"CTR-{r.ContractId:00000}",
                r.Description,
                r.CostUsd,
                r.ExchangeRate,
                r.LocalCostZar,
                r.Status,
                r.CreatedAt))
            .ToListAsync();

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<ServiceRequestDto>> CreateServiceRequest(CreateServiceRequestRequest request, CancellationToken cancellationToken)
    {
        var contract = await _db.Contracts.FirstOrDefaultAsync(c => c.Id == request.ContractId, cancellationToken);
        if (contract == null)
        {
            return BadRequest("The selected contract does not exist.");
        }

        var rate = await _currencyRateProvider.GetUsdToZarRateAsync(cancellationToken);
        var serviceRequest = _serviceRequestFactory.Create(contract, request.Description, request.CostUsd, rate);

        _db.ServiceRequests.Add(serviceRequest);
        await _db.SaveChangesAsync(cancellationToken);

        var dto = new ServiceRequestDto(
            serviceRequest.Id,
            serviceRequest.ContractId,
            $"CTR-{serviceRequest.ContractId:00000}",
            serviceRequest.Description,
            serviceRequest.CostUsd,
            serviceRequest.ExchangeRate,
            serviceRequest.LocalCostZar,
            serviceRequest.Status,
            serviceRequest.CreatedAt);

        return CreatedAtAction(nameof(GetServiceRequests), new { contractId = request.ContractId }, dto);
    }
}
