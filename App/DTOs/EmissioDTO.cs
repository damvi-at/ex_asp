using System.ComponentModel.DataAnnotations;

namespace App.DTOs;

/// <summary>[ApiController] returns 400 automatically when these annotations fail.</summary>
public class EmissioDTO {
    [Required] [MaxLength(100)] public required string Titol { get; set; }

    [Required] public required string Categoria { get; set; }

    [Range(10, 720)] public int DuradaMinuts { get; set; }

    public int CanalId { get; set; }
}