using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Projekt.Services.Interfaces;

namespace Projekt.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly IReportingService _reportingService;

    public HomeController(IReportingService reportingService)
    {
        _reportingService = reportingService;
    }

    public async Task<IActionResult> Index()
    {
        var model = await _reportingService.GetDashboardAsync();
        return View(model);
    }

    [AllowAnonymous]
    public IActionResult Error()
    {
        return View();
    }
}
