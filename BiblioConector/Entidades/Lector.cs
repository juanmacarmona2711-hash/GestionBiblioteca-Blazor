using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace BiblioConector.Entidades
{
    public class Lector
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Identificacion { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; } = string.Empty;

        public string Tipo { get; set; } = "Estudiante";
        public string? Telefono { get; set; }

        [JsonIgnore]
        public List<Prestamo> Prestamos { get; set; } = new();
    }
}