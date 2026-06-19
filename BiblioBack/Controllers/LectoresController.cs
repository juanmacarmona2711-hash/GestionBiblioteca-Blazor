using BiblioBack.Data;
using BiblioConector.Entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BiblioBack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LectoresController : ControllerBase
    {
        private readonly DataContext _context;
        public LectoresController(DataContext context) => _context = context;

        // GET: api/Lectores
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Lector>>> GetLectores()
            => await _context.Lectores.ToListAsync();

        // GET: api/Lectores/1001
        [HttpGet("{id}")]
        public async Task<ActionResult<Lector>> GetLector(int id)
        {
            var lector = await _context.Lectores.FindAsync(id);
            return lector is null ? NotFound() : lector;
        }

        // POST: api/Lectores
        [HttpPost]
        public async Task<ActionResult<Lector>> PostLector(Lector lector)
        {
            var existe = await _context.Lectores.AnyAsync(l => l.Identificacion == lector.Identificacion);
            if (existe)
                return BadRequest("Ya existe un lector con esa identificación.");

            _context.Lectores.Add(lector);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetLector), new { id = lector.Identificacion }, lector);
        }

        // PUT: api/Lectores/1001
        [HttpPut("{id}")]
        public async Task<IActionResult> PutLector(int id, Lector lector)
        {
            if (id != lector.Identificacion) return BadRequest();

            _context.Entry(lector).State = EntityState.Modified;
            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Lectores.Any(e => e.Identificacion == id)) return NotFound();
                throw;
            }
            return NoContent();
        }

        // DELETE: api/Lectores/1001
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLector(int id)
        {
            var lector = await _context.Lectores.FindAsync(id);
            if (lector is null) return NotFound();

            var tienePrestamos = await _context.Prestamos
                .AnyAsync(p => p.IdentificacionLector == id && p.EstadoPrestamo == "Activo");

            if (tienePrestamos)
                return BadRequest("No se puede eliminar un lector con préstamos activos.");

            _context.Lectores.Remove(lector);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}