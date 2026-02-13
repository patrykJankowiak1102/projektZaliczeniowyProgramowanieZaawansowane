using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Projekt.Models.ViewModels;
using Projekt.Security;
using Projekt.Services.Interfaces;

namespace Projekt.Controllers;

[Authorize(Roles = "Admin,Employee")]
public class DocumentsController : Controller
{
    private readonly IDocumentService _documentService;
    private readonly IAuthorizationService _authorizationService;

    public DocumentsController(IDocumentService documentService, IAuthorizationService authorizationService)
    {
        _documentService = documentService;
        _authorizationService = authorizationService;
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] DocumentFilterViewModel filters, string sortBy = "receivedDate", string sortDir = "desc", int page = 1)
    {
        var model = await _documentService.GetListViewModelAsync(filters, sortBy, sortDir, page, 10);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var model = await _documentService.GetDetailsAsync(id);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = await _documentService.GetCreateViewModelAsync();
        return View(model);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DocumentUpsertViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var vm = await _documentService.GetCreateViewModelAsync();
            model.Cases = vm.Cases;
            model.Senders = vm.Senders;
            model.Employees = vm.Employees;
            return View(model);
        }

        var result = await _documentService.CreateAsync(model);
        if (!result.Success)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            var vm = await _documentService.GetCreateViewModelAsync();
            model.Cases = vm.Cases;
            model.Senders = vm.Senders;
            model.Employees = vm.Employees;
            return View(model);
        }

        TempData["SuccessMessage"] = "Dokument został dodany.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _documentService.GetEditViewModelAsync(id);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(DocumentUpsertViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var vm = await _documentService.GetEditViewModelAsync(model.Id);
            if (vm is null)
            {
                return NotFound();
            }

            model.Cases = vm.Cases;
            model.Senders = vm.Senders;
            model.Employees = vm.Employees;
            return View(model);
        }

        var result = await _documentService.UpdateAsync(model);
        if (!result.Success)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            var vm = await _documentService.GetEditViewModelAsync(model.Id);
            if (vm is null)
            {
                return NotFound();
            }

            model.Cases = vm.Cases;
            model.Senders = vm.Senders;
            model.Employees = vm.Employees;
            return View(model);
        }

        TempData["SuccessMessage"] = "Dokument został zaktualizowany.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var model = await _documentService.GetDetailsAsync(id);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var deleted = await _documentService.DeleteAsync(id);
        TempData["SuccessMessage"] = deleted ? "Dokument został usunięty." : "Nie znaleziono dokumentu.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkResolved(int id, DateTime resolvedDate)
    {
        var authorizationResult = await _authorizationService.AuthorizeAsync(User, id, "CanResolveAssignedDocument");
        if (!authorizationResult.Succeeded)
        {
            return Forbid();
        }

        var result = await _documentService.MarkResolvedAsync(id, resolvedDate);
        if (!result.Success)
        {
            TempData["ErrorMessage"] = string.Join(" ", result.Errors);
        }
        else
        {
            TempData["SuccessMessage"] = "Dokument został oznaczony jako załatwiony.";
        }

        return RedirectToAction(nameof(Details), new { id });
    }
}
