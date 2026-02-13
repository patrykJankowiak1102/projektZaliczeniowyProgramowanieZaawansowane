using System.ComponentModel.DataAnnotations;
using Projekt.Models.Entities;

namespace Projekt.Models.ViewModels;

public class CaseEditViewModel
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    [Display(Name = "Tytuł sprawy")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Status")]
    public CaseStatus Status { get; set; } = CaseStatus.InProgress;
}
