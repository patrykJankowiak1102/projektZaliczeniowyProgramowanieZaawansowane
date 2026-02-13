using Projekt.Models.ViewModels;

namespace Projekt.Services.Interfaces;

public interface IDocumentService
{
    Task<DocumentListViewModel> GetListViewModelAsync(DocumentFilterViewModel filters, string sortBy, string sortDir, int pageNumber, int pageSize);
    Task<DocumentDetailsViewModel?> GetDetailsAsync(int id);
    Task<DocumentUpsertViewModel> GetCreateViewModelAsync();
    Task<DocumentUpsertViewModel?> GetEditViewModelAsync(int id);
    Task<(bool Success, List<string> Errors)> CreateAsync(DocumentUpsertViewModel model);
    Task<(bool Success, List<string> Errors)> UpdateAsync(DocumentUpsertViewModel model);
    Task<bool> DeleteAsync(int id);
    Task<(bool Success, List<string> Errors)> MarkResolvedAsync(int id, DateTime resolvedDate);
    Task<IReadOnlyList<DocumentListItemViewModel>> GetResolvedReportAsync(DocumentFilterViewModel filters);
    Task<IReadOnlyList<DocumentListItemViewModel>> GetUnresolvedReportAsync(DocumentFilterViewModel filters);
}
