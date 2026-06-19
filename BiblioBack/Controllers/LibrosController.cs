using BiblioBack.Data;
using BiblioConector.Entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BiblioBack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibrosController : ControllerBase
    {
        private readonly DataContext _context;
        public LibrosController(DataContext context) => _context = context;

        // GET: api/Libros
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Libro>>> GetLibros()
            => await _context.Libros.ToListAsync();

        // GET: api/Libros/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Libro>> GetLibro(int id)
        {
            var libro = await _context.Libros.FindAsync(id);
            return libro is null ? NotFound() : libro;
        }

        // POST: api/Libros
        [HttpPost]
        public async Task<ActionResult<Libro>> PostLibro(Libro libro)
        {
            var existe = await _context.Libros.AnyAsync(l => l.Codigo == libro.Codigo);
            if (existe)
                return BadRequest("Ya existe un libro con ese código.");

            _context.Libros.Add(libro);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetLibro), new { id = libro.Codigo }, libro);
        }

        // PUT: api/Libros/
        [HttpPut("{id}")]
        public async Task<IActionResult> PutLibro(int id, Libro libro, [FromQuery] int? lectorId)
        {
            if (id != libro.Codigo) return BadRequest();

            if (libro.Estado == "Disponible")
            {
                var prestamosActivos = await _context.Prestamos
                    .Where(p => p.CodigoLibro == id && p.EstadoPrestamo == "Activo")
                    .ToListAsync();
                foreach (var p in prestamosActivos)
                {
                    p.EstadoPrestamo = "Reintegrado";
                    p.FechaDevolucion = DateTime.Today;
                }
            }

            if (libro.Estado == "Prestado")
            {
                bool tienePrestamoActivo = await _context.Prestamos
                    .AnyAsync(p => p.CodigoLibro == id && p.EstadoPrestamo == "Activo");

                if (!tienePrestamoActivo)
                {
                    if (lectorId is null or 0)
                        return BadRequest("Debe especificar un lector para crear el préstamo.");

                    var lector = await _context.Lectores.FindAsync(lectorId.Value);
                    if (lector is null)
                        return NotFound("Lector no encontrado.");

                    _context.Prestamos.Add(new Prestamo
                    {
                        CodigoLibro = id,
                        IdentificacionLector = lectorId.Value,
                        FechaPrestamo = DateTime.Today,
                        FechaDevolucion = null,
                        EstadoPrestamo = "Activo"
                    });
                }
            }

            _context.Entry(libro).State = EntityState.Modified;
            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Libros.Any(e => e.Codigo == id)) return NotFound();
                throw;
            }
            return NoContent();
        }

        // DELETE: api/Libros/
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLibro(int id)
        {
            var libro = await _context.Libros.FindAsync(id);
            if (libro is null) return NotFound();

            var prestamosAsociados = await _context.Prestamos
                .Where(p => p.CodigoLibro == id)
                .ToListAsync();

            if (prestamosAsociados.Any())
                _context.Prestamos.RemoveRange(prestamosAsociados);

            _context.Libros.Remove(libro);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}