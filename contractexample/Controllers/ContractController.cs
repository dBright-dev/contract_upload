using contractexample.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using contractexample.Data;
using contractexample.Models;

public class ContractsController : Controller
{
    private readonly ApplicationDB _context;

    public ContractsController(ApplicationDB context)
    {
        _context = context;
    }

    // GET: Contracts
    public async Task<IActionResult> Index()
    {
        var contracts = await _context.Contracts.ToListAsync();
        return View(contracts);
    }

    // GET: Contracts/Create
    public IActionResult Create()
    {
        return View(new ContractViewModel());
    }

    // POST: Contracts/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ContractViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var contract = new Contract
        {
            ClientId = model.ClientId,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            Status = model.Status,
            ServiceLevel = model.ServiceLevel,
            ContractValue = model.ContractValue,
            CreatedDate = DateTime.Now,
            LastModified = DateTime.Now
        };

        _context.Contracts.Add(contract);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Contract created successfully!";
        return RedirectToAction(nameof(Index));
    }

    // GET: Contracts/Upload/5
    public IActionResult Upload(int id)
    {
        var contract = _context.Contracts.Find(id);
        if (contract == null)
        {
            TempData["ErrorMessage"] = "Contract not found";
            return RedirectToAction(nameof(Index));
        }

        ViewBag.ContractID = id;
        return View("UploadDoc");
    }

    // POST: Contracts/UploadDoc/5
    [HttpPost]
    public async Task<IActionResult> UploadDoc(int id, IFormFile pdfFile)
    {
        if (pdfFile == null || pdfFile.Length == 0)
        {
            TempData["ErrorMessage"] = "Please upload a file";
            return RedirectToAction("Upload", new { id });
        }

        var contract = await _context.Contracts.FindAsync(id);
        if (contract == null)
        {
            TempData["ErrorMessage"] = "Contract not found";
            return RedirectToAction("Index");
        }

        var filePath = Path.Combine("wwwroot/contracts", pdfFile.FileName);
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await pdfFile.CopyToAsync(stream);
        }

        contract.FilePath = filePath;
        contract.LastModified = DateTime.Now;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "PDF uploaded successfully!";
        return RedirectToAction("Details", new { id });
    }


    // GET: Contracts/Download/5
    public async Task<IActionResult> Download(int id)
    {
        var contract = await _context.Contracts.FindAsync(id);
        if (contract == null || string.IsNullOrEmpty(contract.FilePath))
        {
            TempData["ErrorMessage"] = "Contract or file not found";
            return RedirectToAction(nameof(Index));
        }

        var fileBytes = await System.IO.File.ReadAllBytesAsync(contract.FilePath);
        return File(fileBytes, "application/pdf", Path.GetFileName(contract.FilePath));
    }


    public async Task<IActionResult> Details(int id)
    {
        var contract = await _context.Contracts.FindAsync(id);
        if (contract == null)
        {
            TempData["ErrorMessage"] = "Contract not found";
            return RedirectToAction(nameof(Index));
        }

        return View(contract);
    }

    // GET: Contracts/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var contract = await _context.Contracts.FindAsync(id);
        if (contract == null)
        {
            TempData["ErrorMessage"] = "Contract not found";
            return RedirectToAction(nameof(Index));
        }

        return View(contract);
    }

    // POST: Contracts/DeleteConfirmed/5
    [HttpPost, ActionName("DeleteConfirmed")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var contract = await _context.Contracts.FindAsync(id);
        if (contract == null)
        {
            TempData["ErrorMessage"] = "Contract not found";
            return RedirectToAction(nameof(Index));
        }

        _context.Contracts.Remove(contract);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Contract deleted successfully!";
        return RedirectToAction(nameof(Index));
    }


}
