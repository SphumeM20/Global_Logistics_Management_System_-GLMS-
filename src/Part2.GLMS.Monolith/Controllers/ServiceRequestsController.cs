using GLMS.Domain.Entities;
using GLMS.Domain.Services.Patterns;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Part2.GLMS.Monolith.Data;
using Part2.GLMS.Monolith.Services;

namespace Part2.GLMS.Monolith.Controllers;

public class ServiceRequestsController : Controller
{
    private readonly MonolithDbContext _db;
    private readonly MonolithCurrencyRateProvider _rateProvider;
    private readonly IServiceRequestFactory _factory;

    public ServiceRequestsController(MonolithDbContext db, MonolithCurrencyRateProvider rateProvider, IServiceRequestFactory factory)
    {
        _db = db;
        _rateProvider = rateProvider;
        _factory = factory;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _db.ServiceRequests.Include(r => r.Contract).OrderByDescending(r => r.CreatedAt).ToListAsync());
    }

    public async Task<IActionResult> Create(int contractId)
    {
        ViewBag.Rate = await _rateProvider.GetUsdToZarRateAsync();
        return View(new ServiceRequest { ContractId = contractId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int contractId, string description, decimal costUsd)
    {
        var contract = await _db.Contracts.FindAsync(contractId);
        if (contract == null) return NotFound();
        var rate = await _rateProvider.GetUsdToZarRateAsync();
        try
        {
            var request = _factory.Create(contract, description, costUsd, rate);
            _db.ServiceRequests.Add(request);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ViewBag.Rate = rate;
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(new ServiceRequest { ContractId = contractId, Description = description, CostUsd = costUsd });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetUsdRate()
    {
        return Json(new { rate = await _rateProvider.GetUsdToZarRateAsync() });
    }
}
