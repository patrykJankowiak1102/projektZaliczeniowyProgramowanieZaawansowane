using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Projekt.Models.ViewModels;
using Projekt.Services.Interfaces;

namespace Projekt.Controllers;

[Authorize(Roles = "Admin,Employee")]
public class CasesController : Controller
{
    private readonly ICaseService _caseService;

    public CasesController(ICaseService caseService)
    {
        _caseService = caseService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? phrase, string sortBy = "createdAt", string sortDir = "desc", int page = 1)
    {
        var model = await _caseService.GetListViewModelAsync(phrase, sortBy, sortDir, page, 10);
        return View(model);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = await _caseService.GetCreateViewModelAsync();
        return View(model);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CaseCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model = await _caseService.GetCreateViewModelAsync();
            return View(model);
        }

        var result = await _caseService.CreateAsync(model);
        if (!result.Success)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            model = await _caseService.GetCreateViewModelAsync();
            return View(model);
        }

        TempData["SuccessMessage"] = "Sprawa została utworzona.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _caseService.GetEditViewModelAsync(id);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CaseEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _caseService.UpdateAsync(model);
        if (!result.Success)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            return View(model);
        }

        TempData["SuccessMessage"] = "Sprawa została zaktualizowana.";
        return RedirectToAction(nameof(Index));
    }
}
