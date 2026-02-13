using System.ComponentModel.DataAnnotations;

namespace Projekt.Models.ViewModels;

public class DocumentUpsertViewModel
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Display(Name = "Numer")]
    public string Number { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    [Display(Name = "Nazwa")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(4000)]
    [Display(Name = "Opis")]
    public string? Description { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Data wpływu")]
    public DateTime ReceivedDate { get; set; } = DateTime.Today;

    [Required]
    [Display(Name = "Nadawca")]
    public int SenderId { get; set; }

    [Required]
    [Display(Name = "Sprawa")]
    public int CaseId { get; set; }

    [Display(Name = "Pracownik")]
    public int? AssignedEmployeeId { get; set; }

    [Display(Name = "Załatwiony")]
    public bool IsResolved { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Data załatwienia")]
    public DateTime? ResolvedDate { get; set; }

    public IReadOnlyList<SelectOptionViewModel> Cases { get; set; } = Array.Empty<SelectOptionViewModel>();
    public IReadOnlyList<SelectOptionViewModel> Senders { get; set; } = Array.Empty<SelectOptionViewModel>();
    public IReadOnlyList<SelectOptionViewModel> Employees { get; set; } = Array.Empty<SelectOptionViewModel>();
}
