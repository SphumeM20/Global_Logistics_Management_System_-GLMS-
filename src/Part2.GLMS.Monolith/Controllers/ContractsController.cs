using GLMS.Domain.Entities;
using GLMS.Domain.Enums;
using GLMS.Domain.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Part2.GLMS.Monolith.Data;
using Part2.GLMS.Monolith.Services;

namespace Part2.GLMS.Monolith.Controllers;

public class ContractsController : Controller
{
    private readonly MonolithDbContext _db;
    private readonly IFileValidationService _fileValidation;
    private readonly MonolithFileStorageService _storage;

    public ContractsController(MonolithDbContext db, IFileValidationService fileValidation, MonolithFileStorageService storage)
    {
        _db = db;
        _fileValidation = fileValidation;
        _storage = storage;
    }

    public async Task<IActionResult> Index(ContractStatus? status, DateTime? startDate, DateTime? endDate)
    {
        var query = _db.Contracts.Include(c => c.Client).AsQueryable();
        if (status.HasValue) query = query.Where(c => c.Status == status.Value);
        if (startDate.HasValue) query = query.Where(c => c.StartDate >= startDate.Value);
        if (endDate.HasValue) query = query.Where(c => c.EndDate <= endDate.Value);
        ViewBag.Status = status;
        ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
        ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");
        return View(await query.OrderByDescending(c => c.StartDate).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        await PopulateClientsAsync();
        return View(new Contract());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Contract contract, IFormFile? signedAgreement)
    {
        if (signedAgreement is { Length: > 0 })
        {
            _fileValidation.ValidateSignedAgreement(signedAgreement.FileName, signedAgreement.ContentType);
            var file = await _storage.SaveAsync(signedAgreement);
            contract.SignedAgreementFileName = file.FileName;
            contract.SignedAgreementPath = file.FullPath;
        }

        if (!ModelState.IsValid)
        {
            await PopulateClientsAsync();
            return View(contract);
        }

        _db.Contracts.Add(contract);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> DownloadAgreement(int id)
    {
        var contract = await _db.Contracts.FindAsync(id);
        if (contract?.SignedAgreementPath == null || !System.IO.File.Exists(contract.SignedAgreementPath)) return NotFound();
        return PhysicalFile(contract.SignedAgreementPath, "application/pdf", contract.SignedAgreementFileName ?? "agreement.pdf");
    }

    private async Task PopulateClientsAsync()
    {
        ViewBag.Clients = new SelectList(await _db.Clients.OrderBy(c => c.Name).ToListAsync(), "Id", "Name");
    }
}
