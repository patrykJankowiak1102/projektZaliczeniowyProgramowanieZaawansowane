using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Projekt.Models.ViewModels;
using Projekt.Services.Interfaces;

namespace Projekt.Controllers;

[Authorize(Roles = "Admin,Employee")]
public class ReportsController : Controller
{
    private readonly IDocumentService _documentService;

    public ReportsController(IDocumentService documentService)
    {
        _documentService = documentService;
    }

    [HttpGet]
    public async Task<IActionResult> Resolved([FromQuery] DocumentFilterViewModel filters)
    {
        filters.IsResolved = true;
        var data = await _documentService.GetListViewModelAsync(filters, "receivedDate", "desc", 1, 500);
        ViewData["Title"] = "Raport dokumentów załatwionych";
        ViewData["IsResolvedReport"] = true;
        return View("DocumentReport", data);
    }

    [HttpGet]
    public async Task<IActionResult> Unresolved([FromQuery] DocumentFilterViewModel filters)
    {
        filters.IsResolved = false;
        var data = await _documentService.GetListViewModelAsync(filters, "receivedDate", "desc", 1, 500);
        ViewData["Title"] = "Raport dokumentów niezałatwionych";
        ViewData["IsResolvedReport"] = false;
        return View("DocumentReport", data);
    }
}
