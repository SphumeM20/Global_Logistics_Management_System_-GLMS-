using GLMS.Domain.Enums;
using GLMS.Mvc.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GLMS.Mvc.Controllers;

public class ContractsController : Controller
{
    private readonly GlmsApiClient _apiClient;

    public ContractsController(GlmsApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index(ContractStatus? status, DateTime? startDate, DateTime? endDate)
    {
        ViewBag.Status = status;
        ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
        ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");
        return View(await _apiClient.GetContractsAsync(status, startDate, endDate));
    }

    public async Task<IActionResult> Details(int id)
    {
        var contract = await _apiClient.GetContractAsync(id);
        if (contract == null) return NotFound();
        ViewBag.ServiceRequests = await _apiClient.GetServiceRequestsAsync(id);
        return View(contract);
    }

    public async Task<IActionResult> Create()
    {
        await PopulateClientsAsync();
        return View(new CreateContractViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateContractViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateClientsAsync();
            return View(model);
        }

        try
        {
            await _apiClient.CreateContractAsync(model);
            return RedirectToAction(nameof(Index));
        }
        catch (HttpRequestException ex)
        {
            ModelState.AddModelError(string.Empty, "Could not create contract. " + ex.Message);
            await PopulateClientsAsync();
            return View(model);
        }
    }


    public async Task<IActionResult> DownloadAgreement(int id)
    {
        try
        {
            var file = await _apiClient.DownloadAgreementAsync(id);
            return File(file.Bytes, file.ContentType, file.FileName);
        }
        catch (HttpRequestException)
        {
            return NotFound("No signed agreement is available for this contract.");
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, ContractStatus status)
    {
        await _apiClient.UpdateContractStatusAsync(id, status);
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task PopulateClientsAsync()
    {
        var clients = await _apiClient.GetClientsAsync();
        ViewBag.Clients = new SelectList(clients, "Id", "Name");
    }
}
