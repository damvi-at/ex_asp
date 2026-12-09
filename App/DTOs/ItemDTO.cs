using System.ComponentModel.DataAnnotations;

namespace App.DTOs;

/// <summary>[ApiController] returns 400 automatically when these annotations fail.</summary>
public class ItemDTO {
    [Required, MaxLength(100)]
    public required string Name { get; set; }

    [Range(0, 100)]
    public decimal Price { get; set; }

    [Required]
    public required string Category { get; set; }
}
