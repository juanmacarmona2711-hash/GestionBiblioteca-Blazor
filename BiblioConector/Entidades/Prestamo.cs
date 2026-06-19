using System.Text.Json.Serialization;

namespace BiblioConector.Entidades
{
    public class Prestamo
    {
        public int IdPrestamo { get; set; }
        public int IdentificacionLector { get; set; }
        public int CodigoLibro { get; set; }
        public DateTime FechaPrestamo { get; set; } = DateTime.Today;
        public DateTime? FechaDevolucion { get; set; }
        public string EstadoPrestamo { get; set; } = "Activo";

        [JsonIgnore]
        public Lector? Lector { get; set; }
        [JsonIgnore]
        public Libro? Libro { get; set; }
    }
}
