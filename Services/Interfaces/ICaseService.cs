using Projekt.Models.ViewModels;

namespace Projekt.Services.Interfaces;

public interface ICaseService
{
    Task<CaseListViewModel> GetListViewModelAsync(string? phrase, string sortBy, string sortDir, int pageNumber, int pageSize);
    Task<CaseCreateViewModel> GetCreateViewModelAsync();
    Task<(bool Success, List<string> Errors)> CreateAsync(CaseCreateViewModel model);
    Task<CaseEditViewModel?> GetEditViewModelAsync(int id);
    Task<(bool Success, List<string> Errors)> UpdateAsync(CaseEditViewModel model);
}
