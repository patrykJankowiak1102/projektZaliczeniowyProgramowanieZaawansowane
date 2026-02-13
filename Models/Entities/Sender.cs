using System.ComponentModel.DataAnnotations;

namespace Projekt.Models.Entities;

public class Sender
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Address { get; set; }

    [MaxLength(200)]
    public string? Email { get; set; }

    [MaxLength(50)]
    public string? Phone { get; set; }

    public ICollection<Document> Documents { get; set; } = new List<Document>();
}
