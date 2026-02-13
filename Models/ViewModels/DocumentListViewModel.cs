namespace Projekt.Models.ViewModels;

public class DocumentListViewModel
{
    public PagedResult<DocumentListItemViewModel> PagedDocuments { get; set; } = new();
    public DocumentFilterViewModel Filters { get; set; } = new();
    public IReadOnlyList<SelectOptionViewModel> Cases { get; set; } = Array.Empty<SelectOptionViewModel>();
    public IReadOnlyList<SelectOptionViewModel> Employees { get; set; } = Array.Empty<SelectOptionViewModel>();
    public string SortBy { get; set; } = "receivedDate";
    public string SortDir { get; set; } = "desc";
}
