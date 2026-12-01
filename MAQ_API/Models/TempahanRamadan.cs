using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MAQ_API.Models;

public class TempahanRamadan
{
    [Key]
    public int TempahanRamadanId { get; set; }

    public DateOnly BookedDate { get; set; }

    [Required, MaxLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string ContactNumber { get; set; } = string.Empty;

    [MaxLength(20)] public string? ICNumber { get; set; } = string.Empty;
    public int? Age { get; set; }
    
    // Primitive collection: EF stores this as a JSON array in a longtext column.
    // Do not put [MaxLength] here - it caps the whole JSON payload (e.g. varchar(100)).
    public List<string>? ArwahName { get; set; }
    
    [MaxLength(200)]
    public string? Address { get; set; } = string.Empty;

    [Column(TypeName = "decimal(10,2)")]
    [Range(0, 99999999.99)]
    public decimal Amount { get; set; }

    public DateTime CreatedAt { get; set; }

    /// <summary>Soft delete: hidden from every query by a global filter; the row and its payments are kept.</summary>
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
}
