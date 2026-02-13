using Projekt.Models.Entities;

namespace Projekt.Models.ViewModels;

public class CaseListItemViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public CaseStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public int DocumentsCount { get; set; }
}
