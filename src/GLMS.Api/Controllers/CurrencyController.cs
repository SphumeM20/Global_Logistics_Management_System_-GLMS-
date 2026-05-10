using GLMS.Api.Services;
using GLMS.Domain.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GLMS.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class CurrencyController : ControllerBase
{
    private readonly ICurrencyRateProvider _currencyRateProvider;

    public CurrencyController(ICurrencyRateProvider currencyRateProvider)
    {
        _currencyRateProvider = currencyRateProvider;
    }

    [HttpGet("usd-zar")]
    public async Task<ActionResult<CurrencyRateDto>> GetUsdToZar(CancellationToken cancellationToken)
    {
        var rate = await _currencyRateProvider.GetUsdToZarRateAsync(cancellationToken);
        return Ok(new CurrencyRateDto("USD", "ZAR", rate));
    }
}
