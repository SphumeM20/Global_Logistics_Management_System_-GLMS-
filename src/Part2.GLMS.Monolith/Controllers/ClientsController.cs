using GLMS.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Part2.GLMS.Monolith.Data;

namespace Part2.GLMS.Monolith.Controllers;

public class ClientsController : Controller
{
    private readonly MonolithDbContext _db;
    public ClientsController(MonolithDbContext db) => _db = db;
    public async Task<IActionResult> Index() => View(await _db.Clients.OrderBy(c => c.Name).ToListAsync());
    public IActionResult Create() => View(new Client());
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Client client)
    {
        if (!ModelState.IsValid) return View(client);
        _db.Clients.Add(client);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
