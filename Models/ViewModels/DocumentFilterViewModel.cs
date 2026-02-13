using System.ComponentModel.DataAnnotations;

namespace Projekt.Models.ViewModels;

public class DocumentFilterViewModel
{
    public string? Phrase { get; set; }
    public int? CaseId { get; set; }
    public int? AssignedEmployeeId { get; set; }
    public bool? IsResolved { get; set; }

    [DataType(DataType.Date)]
    public DateTime? ReceivedFrom { get; set; }

    [DataType(DataType.Date)]
    public DateTime? ReceivedTo { get; set; }
}
