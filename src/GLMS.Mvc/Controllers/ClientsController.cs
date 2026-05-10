using GLMS.Domain.Dtos;
using GLMS.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace GLMS.Mvc.Controllers;

public class ClientsController : Controller
{
    private readonly GlmsApiClient _apiClient;

    public ClientsController(GlmsApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _apiClient.GetClientsAsync());
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateClientRequest request)
    {
        if (!ModelState.IsValid) return View(request);
        await _apiClient.CreateClientAsync(request);
        return RedirectToAction(nameof(Index));
    }
}
