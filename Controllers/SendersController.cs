using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Projekt.Models.ViewModels;
using Projekt.Services.Interfaces;

namespace Projekt.Controllers;

[Authorize(Roles = "Admin")]
public class SendersController : Controller
{
    private readonly ISenderManagementService _senderManagementService;

    public SendersController(ISenderManagementService senderManagementService)
    {
        _senderManagementService = senderManagementService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = await _senderManagementService.GetAllAsync();
        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new SenderCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SenderCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _senderManagementService.CreateAsync(model);
        if (!result.Success)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            return View(model);
        }

        TempData["SuccessMessage"] = "Nadawca został dodany.";
        return RedirectToAction(nameof(Index));
    }
}
