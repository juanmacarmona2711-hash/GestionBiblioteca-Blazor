namespace BiblioConector.DTOs
{
    /// <summary>
    /// DTO plano que devuelve el API al front — sin propiedades de navegación
    /// para no exponer schemas extra en Swagger.
    /// </summary>
    public class PrestamoDto
    {
        public int IdPrestamo { get; set; }
        public int IdentificacionLector { get; set; }
        public string NombreLector { get; set; } = string.Empty;
        public int CodigoLibro { get; set; }
        public string TituloLibro { get; set; } = string.Empty;
        public DateTime FechaPrestamo { get; set; }
        public DateTime? FechaDevolucion { get; set; }
        public string EstadoPrestamo { get; set; } = "Activo";
    }
}
