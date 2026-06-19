using BiblioBack.Data;
using BiblioConector.DTOs;
using BiblioConector.Entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BiblioBack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrestamosController : ControllerBase
    {
        private readonly DataContext _context;
        public PrestamosController(DataContext context) => _context = context;

        // GET: api/Prestamos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PrestamoDto>>> GetPrestamos()
        {
            var lista = await _context.Prestamos
                .Include(p => p.Lector)
                .Include(p => p.Libro)
                .OrderBy(p => p.EstadoPrestamo)   
                .ThenBy(p => p.FechaPrestamo)
                .ToListAsync();

            return lista.Select(p => new PrestamoDto
            {
                IdPrestamo           = p.IdPrestamo,
                IdentificacionLector = p.IdentificacionLector,
                NombreLector         = p.Lector?.Nombre ?? p.IdentificacionLector.ToString(),
                CodigoLibro          = p.CodigoLibro,
                TituloLibro          = p.Libro?.Titulo ?? p.CodigoLibro.ToString(),
                FechaPrestamo        = p.FechaPrestamo,
                FechaDevolucion      = p.FechaDevolucion,
                EstadoPrestamo       = p.EstadoPrestamo
            }).ToList();
        }

        //// GET: api/Prestamos/
        [HttpGet("{id}")]
        public async Task<ActionResult<PrestamoDto>> GetPrestamo(int id)
        {
            var p = await _context.Prestamos
                .Include(p => p.Lector)
                .Include(p => p.Libro)
                .FirstOrDefaultAsync(p => p.IdPrestamo == id);

            if (p is null) return NotFound();

            return new PrestamoDto
            {
                IdPrestamo           = p.IdPrestamo,
                IdentificacionLector = p.IdentificacionLector,
                NombreLector         = p.Lector?.Nombre ?? p.IdentificacionLector.ToString(),
                CodigoLibro          = p.CodigoLibro,
                TituloLibro          = p.Libro?.Titulo ?? p.CodigoLibro.ToString(),
                FechaPrestamo        = p.FechaPrestamo,
                FechaDevolucion      = p.FechaDevolucion,
                EstadoPrestamo       = p.EstadoPrestamo
            };
        }

        // POST: api/Prestamos 
        [HttpPost]
        public async Task<ActionResult<PrestamoDto>> PostPrestamo(Prestamo prestamo)
        {
            var libro = await _context.Libros.FindAsync(prestamo.CodigoLibro);
            if (libro is null) return NotFound("Libro no encontrado.");
            if (libro.Estado == "Prestado")
                return BadRequest("El libro ya está prestado en este momento.");

            var lector = await _context.Lectores.FindAsync(prestamo.IdentificacionLector);
            if (lector is null) return NotFound("Lector no encontrado. Verifique la identificación.");

            var reintegradosAnteriores = await _context.Prestamos
                .Where(p => p.CodigoLibro == prestamo.CodigoLibro
                         && p.EstadoPrestamo == "Reintegrado")
                .ToListAsync();

            if (reintegradosAnteriores.Any())
                _context.Prestamos.RemoveRange(reintegradosAnteriores);
        
            libro.Estado             = "Prestado";
            prestamo.FechaPrestamo   = DateTime.Today;
            prestamo.EstadoPrestamo  = "Activo";
            prestamo.FechaDevolucion = null;

            _context.Prestamos.Add(prestamo);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPrestamo), new { id = prestamo.IdPrestamo },
                new PrestamoDto
                {
                    IdPrestamo           = prestamo.IdPrestamo,
                    IdentificacionLector = prestamo.IdentificacionLector,
                    NombreLector         = lector.Nombre,
                    CodigoLibro          = prestamo.CodigoLibro,
                    TituloLibro          = libro.Titulo,
                    FechaPrestamo        = prestamo.FechaPrestamo,
                    FechaDevolucion      = prestamo.FechaDevolucion,
                    EstadoPrestamo       = prestamo.EstadoPrestamo
                });
        }

        // PUT: api/Prestamos/5 
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPrestamo(int id, Prestamo prestamo)
        {
            if (id != prestamo.IdPrestamo) return BadRequest();

            if (prestamo.EstadoPrestamo == "Reintegrado")
            {
                var libro = await _context.Libros.FindAsync(prestamo.CodigoLibro);
                if (libro is not null) libro.Estado = "Disponible";
                prestamo.FechaDevolucion = DateTime.Today;
            }

            _context.Entry(prestamo).State = EntityState.Modified;
            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Prestamos.Any(e => e.IdPrestamo == id)) return NotFound();
                throw;
            }
            return NoContent();
        }

        // DELETE: api/Prestamos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePrestamo(int id)
        {
            var prestamo = await _context.Prestamos.FindAsync(id);
            if (prestamo is null) return NotFound();

            if (prestamo.EstadoPrestamo == "Activo")
            {
                var libro = await _context.Libros.FindAsync(prestamo.CodigoLibro);
                if (libro is not null) libro.Estado = "Disponible";
            }

            _context.Prestamos.Remove(prestamo);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
