using Projekt.Models.ViewModels;

namespace Projekt.Services.Interfaces;

public interface IEmployeeManagementService
{
    Task<IReadOnlyList<EmployeeListItemViewModel>> GetAllAsync();
    Task<(bool Success, List<string> Errors)> CreateAsync(EmployeeCreateViewModel model);
}
