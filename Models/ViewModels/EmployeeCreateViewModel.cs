using System.ComponentModel.DataAnnotations;

namespace Projekt.Models.ViewModels;

public class EmployeeCreateViewModel
{
    [Required]
    [MaxLength(200)]
    [Display(Name = "Imię i nazwisko")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Hasło")]
    public string Password { get; set; } = string.Empty;
}
