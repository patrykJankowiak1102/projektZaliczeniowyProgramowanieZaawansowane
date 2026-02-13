using System.ComponentModel.DataAnnotations;

namespace Projekt.Models.Entities;

public class Document
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Number { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(4000)]
    public string? Description { get; set; }

    [Required]
    public DateTime ReceivedDate { get; set; }

    [Required]
    public int SenderId { get; set; }

    public Sender? Sender { get; set; }

    [Required]
    public int CaseId { get; set; }

    public Case? Case { get; set; }

    public int? AssignedEmployeeId { get; set; }

    public Employee? AssignedEmployee { get; set; }

    public bool IsResolved { get; set; }

    public DateTime? ResolvedDate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
