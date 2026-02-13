using Microsoft.EntityFrameworkCore;
using Projekt.Models.ViewModels;
using Projekt.Repositories.Interfaces;
using Projekt.Services.Interfaces;

namespace Projekt.Services.Implementations;

public class ReportingService : IReportingService
{
    private readonly IDocumentRepository _documentRepository;

    public ReportingService(IDocumentRepository documentRepository)
    {
        _documentRepository = documentRepository;
    }

    public async Task<DashboardViewModel> GetDashboardAsync()
    {
        var baseQuery = _documentRepository.Query();

        var resolvedCount = await baseQuery.CountAsync(document => document.IsResolved);
        var unresolvedCount = await baseQuery.CountAsync(document => !document.IsResolved);

        var topCases = await baseQuery
            .Include(document => document.Case)
            .GroupBy(document => new { document.CaseId, CaseTitle = document.Case!.Title })
            .Select(group => new CaseDocumentCountViewModel
            {
                CaseId = group.Key.CaseId,
                CaseTitle = group.Key.CaseTitle,
                DocumentsCount = group.Count()
            })
            .OrderByDescending(item => item.DocumentsCount)
            .Take(5)
            .ToListAsync();

        var docsPerEmployee = await baseQuery
            .Include(document => document.AssignedEmployee)
            .GroupBy(document => new { document.AssignedEmployeeId, EmployeeName = document.AssignedEmployee != null ? document.AssignedEmployee.FullName : "Nieprzypisane" })
            .Select(group => new EmployeeDocumentCountViewModel
            {
                EmployeeId = group.Key.AssignedEmployeeId,
                EmployeeName = group.Key.EmployeeName,
                DocumentsCount = group.Count()
            })
            .OrderByDescending(item => item.DocumentsCount)
            .ToListAsync();

        return new DashboardViewModel
        {
            ResolvedCount = resolvedCount,
            UnresolvedCount = unresolvedCount,
            TopCases = topCases,
            DocumentsPerEmployee = docsPerEmployee
        };
    }
}
