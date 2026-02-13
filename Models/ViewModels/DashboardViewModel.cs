namespace Projekt.Models.ViewModels;

public class DashboardViewModel
{
    public int ResolvedCount { get; set; }
    public int UnresolvedCount { get; set; }
    public IReadOnlyList<CaseDocumentCountViewModel> TopCases { get; set; } = Array.Empty<CaseDocumentCountViewModel>();
    public IReadOnlyList<EmployeeDocumentCountViewModel> DocumentsPerEmployee { get; set; } = Array.Empty<EmployeeDocumentCountViewModel>();
}

public class CaseDocumentCountViewModel
{
    public int CaseId { get; set; }
    public string CaseTitle { get; set; } = string.Empty;
    public int DocumentsCount { get; set; }
}

public class EmployeeDocumentCountViewModel
{
    public int? EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public int DocumentsCount { get; set; }
}
