using System.ComponentModel.DataAnnotations;

namespace BiblioConector.Entidades
{
    public class Libro
    {
        [Key]
        [Required]
        public int Codigo { get; set; }

        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(100, ErrorMessage = "El título no puede superar 100 caracteres")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El autor es obligatorio")]
        [StringLength(80, ErrorMessage = "El autor no puede superar 80 caracteres")]
        public string Autor { get; set; } = string.Empty;

        [StringLength(20)]
        public string Estado { get; set; } = "Disponible";

        public List<Prestamo> Prestamos { get; set; } = new();
    }
}