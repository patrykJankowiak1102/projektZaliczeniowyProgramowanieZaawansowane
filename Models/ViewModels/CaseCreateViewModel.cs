using System.ComponentModel.DataAnnotations;

namespace Projekt.Models.ViewModels;

public class CaseCreateViewModel
{
    [Required]
    [MaxLength(200)]
    [Display(Name = "Tytuł sprawy")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Dokumenty do przypisania")]
    public List<int> DocumentIds { get; set; } = [];

    public IReadOnlyList<DocumentListItemViewModel> OpenDocuments { get; set; } = Array.Empty<DocumentListItemViewModel>();
}
