using Projekt.Models.ViewModels;

namespace Projekt.Services.Interfaces;

public interface ISenderManagementService
{
    Task<IReadOnlyList<SenderListItemViewModel>> GetAllAsync();
    Task<(bool Success, List<string> Errors)> CreateAsync(SenderCreateViewModel model);
}
