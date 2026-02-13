using System.ComponentModel.DataAnnotations;

namespace Projekt.Models.ViewModels;

public class SenderCreateViewModel
{
    [Required]
    [MaxLength(200)]
    [Display(Name = "Nazwa")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    [Display(Name = "Adres")]
    public string? Address { get; set; }

    [EmailAddress]
    [MaxLength(200)]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [MaxLength(50)]
    [Display(Name = "Telefon")]
    public string? Phone { get; set; }
}
