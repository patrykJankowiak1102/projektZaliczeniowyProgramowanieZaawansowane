using System.ComponentModel.DataAnnotations;

namespace Projekt.Models.Entities;

public class Case
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public CaseStatus Status { get; set; } = CaseStatus.InProgress;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ClosedAt { get; set; }

    public ICollection<Document> Documents { get; set; } = new List<Document>();
}
