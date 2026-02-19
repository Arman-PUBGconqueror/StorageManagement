using System.ComponentModel.DataAnnotations;

namespace StorageManagement.Models;

public class Product
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; }

    [Required]
    [StringLength(50)]
    public string Category { get; set; }

    [Range(0, int.MaxValue)]
    public int Quantity { get; set; }

    [Range(0, int.MaxValue)]
    public int MinimumQuantity { get; set; }

    public DateTime? LastOutOfStockDate { get; set; }

    public decimal Price { get; set; } = 0;

    public DateTime? ExpirationDate { get; set; }

    public string Location { get; set; } = string.Empty;
}
