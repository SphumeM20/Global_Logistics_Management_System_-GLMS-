using GLMS.Domain.Dtos;
using GLMS.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace GLMS.Mvc.Controllers;

public class ServiceRequestsController : Controller
{
    private readonly GlmsApiClient _apiClient;

    public ServiceRequestsController(GlmsApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index(int? contractId)
    {
        return View(await _apiClient.GetServiceRequestsAsync(contractId));
    }

    public async Task<IActionResult> Create(int contractId)
    {
        var rate = await _apiClient.GetUsdToZarRateAsync();
        ViewBag.Rate = rate.Rate;
        return View(new CreateServiceRequestRequest(contractId, string.Empty, 0));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateServiceRequestRequest request)
    {
        try
        {
            await _apiClient.CreateServiceRequestAsync(request);
            return RedirectToAction("Details", "Contracts", new { id = request.ContractId });
        }
        catch (HttpRequestException ex)
        {
            var rate = await _apiClient.GetUsdToZarRateAsync();
            ViewBag.Rate = rate.Rate;
            ModelState.AddModelError(string.Empty, "Could not create service request. The contract may not be active. " + ex.Message);
            return View(request);
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetUsdRate()
    {
        var rate = await _apiClient.GetUsdToZarRateAsync();
        return Json(rate);
    }
}
