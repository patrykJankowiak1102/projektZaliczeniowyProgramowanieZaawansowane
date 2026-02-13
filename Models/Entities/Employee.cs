using System.ComponentModel.DataAnnotations;

namespace Projekt.Models.Entities;

public class Employee
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public string IdentityUserId { get; set; } = string.Empty;

    public ApplicationUser? IdentityUser { get; set; }

    public ICollection<Document> AssignedDocuments { get; set; } = new List<Document>();
}
