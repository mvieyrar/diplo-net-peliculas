using Microsoft.AspNetCore.Mvc;
using Peliculas.Core.Interfaces;

namespace Peliculas.Presentacion.Mvc.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeliculasController : ControllerBase
    {
        private readonly IPeliculaReglasDeNegocio _peliculaReglasDeNegocio;

        public PeliculasController(IPeliculaReglasDeNegocio peliculaReglasDeNegocio)
        {
            _peliculaReglasDeNegocio = peliculaReglasDeNegocio;
        }

        [HttpGet("{idEncodedkey}/Imagenes")]
        public async Task<IActionResult> ObtenerImagenAsync(string idEncodedkey)
        {
            byte[] bytes;

            bytes = await _peliculaReglasDeNegocio.ObtenerBytesAsync(idEncodedkey);
            if (bytes is null)
                return NotFound(new ProblemDetails { Detail = "Poster no encontrado", Status = 404 });
            return File(bytes, "image/png");
        }
    }
}
