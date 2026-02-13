namespace Projekt.Models.ViewModels;

public class DocumentDetailsViewModel
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime ReceivedDate { get; set; }
    public string SenderName { get; set; } = string.Empty;
    public string CaseTitle { get; set; } = string.Empty;
    public string? AssignedEmployeeName { get; set; }
    public bool IsResolved { get; set; }
    public DateTime? ResolvedDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
