using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Projekt.Models.ViewModels;
using Projekt.Services.Interfaces;

namespace Projekt.Controllers;

[Authorize(Roles = "Admin")]
public class EmployeesController : Controller
{
    private readonly IEmployeeManagementService _employeeManagementService;

    public EmployeesController(IEmployeeManagementService employeeManagementService)
    {
        _employeeManagementService = employeeManagementService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = await _employeeManagementService.GetAllAsync();
        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new EmployeeCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EmployeeCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _employeeManagementService.CreateAsync(model);
        if (!result.Success)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            return View(model);
        }

        TempData["SuccessMessage"] = "Pracownik został dodany.";
        return RedirectToAction(nameof(Index));
    }
}
