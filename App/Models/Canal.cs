using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace App.Models;

public class Canal {
    public Canal() {
        Seguidors = 0;
        Emissions = new HashSet<Emissio>();
    }

    public int CanalID { get; set; }

    [Required] [MaxLength(50)] public string Nom { get; set; }

    [Required] [MaxLength(20)] public string Idioma { get; set; }

    [Range(0, 100000000)] public int Seguidors { get; set; }

    [JsonIgnore] public virtual required ICollection<Emissio> Emissions { get; set; }
}