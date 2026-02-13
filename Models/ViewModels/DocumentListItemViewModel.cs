namespace Projekt.Models.ViewModels;

public class DocumentListItemViewModel
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
    public string CaseTitle { get; set; } = string.Empty;
    public string? AssignedEmployeeName { get; set; }
    public DateTime ReceivedDate { get; set; }
    public bool IsResolved { get; set; }
    public DateTime? ResolvedDate { get; set; }
}
