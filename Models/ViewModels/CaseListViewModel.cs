namespace Projekt.Models.ViewModels;

public class CaseListViewModel
{
    public PagedResult<CaseListItemViewModel> PagedCases { get; set; } = new();
    public string? Phrase { get; set; }
    public string SortBy { get; set; } = "createdAt";
    public string SortDir { get; set; } = "desc";
}
