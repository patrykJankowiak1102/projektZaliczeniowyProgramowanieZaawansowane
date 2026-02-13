using Projekt.Models.ViewModels;

namespace Projekt.Services.Interfaces;

public interface IReportingService
{
    Task<DashboardViewModel> GetDashboardAsync();
}
