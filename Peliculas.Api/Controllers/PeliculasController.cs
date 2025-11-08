using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Peliculas.Api.Entidades;
using Peliculas.Api.Repositorios;

namespace Peliculas.Api.Controllers
{
    /// <summary>
    /// Controlador de pelicula, se hace conexion a la db
    /// </summary>
    /// <param name="context"></param>
    [Route("api/[controller]")]
    [ApiController]
    public class PeliculasController(AppDbContext context) : ControllerBase
    {
        private readonly AppDbContext _context = context;

        /// <summary>
        /// Lista de peliculas
        /// </summary>
        /// <response code="200"></response>
        [HttpGet]
        [ProducesResponseType<List<PeliculaEntidad>>(200)]
        public async Task<ActionResult<IEnumerable<PeliculaEntidad>>> GetPelicula()
        {
            return await _context.Pelicula.ToListAsync();
        }

        /// <summary>
        /// Pelicula por Id
        /// </summary>
        /// <param name="id"></param>
        /// <response code="200">Pelicula</response>
        /// <response code="404">Pelicula no encontrada</response>
        [HttpGet("{id}")]
        public async Task<ActionResult<PeliculaEntidad>> GetPeliculaEntidad(int id)
        {
            var peliculaEntidad = await _context.Pelicula.FindAsync(id);

            if (peliculaEntidad == null)
            {
                return NotFound();
            }

            return peliculaEntidad;
        }

        /// <summary>
        /// Actualizar Pelicula
        /// </summary>
        /// <param name="id"></param>
        /// <param name="peliculaEntidad"></param>
        /// <response code="202">Datos actualizados</response>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPeliculaEntidad(int id, PeliculaEntidad peliculaEntidad)
        {
            PeliculaEntidad peliculaEntidad1;

            peliculaEntidad1 = await _context.Pelicula.FirstOrDefaultAsync(x => x.Id == id);

            if (id != peliculaEntidad1.Id)
            {
                return BadRequest();
            }
            peliculaEntidad1.Titulo = peliculaEntidad.Titulo;
            peliculaEntidad1.Sinopsis = peliculaEntidad.Sinopsis;
            _context.Entry(peliculaEntidad1).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PeliculaEntidadExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return Accepted(new { Mensaje = "Datos actualizados" });
        }

        /// <summary>
        /// Agregar Pelicula
        /// </summary>
        /// <param name="peliculaEntidad"></param>
        /// <response code="201"></response>
        [HttpPost]
        public async Task<ActionResult<PeliculaEntidad>> PostPeliculaEntidad(PeliculaEntidad peliculaEntidad)
        {
            _context.Pelicula.Add(peliculaEntidad);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPeliculaEntidad", new { id = peliculaEntidad.Id }, new { Id = peliculaEntidad.Id, Fecha = DateTime.Now });
        }

        /// <summary>
        /// Borrar pelicula por Id
        /// </summary>
        /// <param name="id"></param>
        /// <response code="202"></response>
        /// <response code="404">Pelicula no encontrada</response>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePeliculaEntidad(int id)
        {
            var peliculaEntidad = await _context.Pelicula.FindAsync(id);
            if (peliculaEntidad == null)
            {
                return NotFound();
            }

            _context.Pelicula.Remove(peliculaEntidad);
            await _context.SaveChangesAsync();

            return Accepted(new { Mensaje = "Pelicula borrada" });
        }

        private bool PeliculaEntidadExists(int id)
        {
            return _context.Pelicula.Any(e => e.Id == id);
        }
    }
}
