using Microsoft.AspNetCore.Mvc;
using Peliculas.Core.Dtos;
using Peliculas.Core.Interfaces;

namespace Peliculas.Presentacion.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeliculasController : ControllerBase
    {
        private readonly IPeliculaReglasDeNegocio _reglasDeNegocio;

        public PeliculasController(IPeliculaReglasDeNegocio reglasDeNegocio) 
        {
            this._reglasDeNegocio = reglasDeNegocio;
        }

        [HttpPost]
        public async Task<IActionResult> AgregarAsync(PeliculaDtoIn peliculaDtoIn)
        {
            IdDto idDto;
            
            idDto = await _reglasDeNegocio.AgregarAsync(peliculaDtoIn);
            return Created("", idDto);
            //return Created($"Peliculas/{idDto.Id}", idDto);
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerAsync([FromQuery] PaginadorDtoIn paginadorDtoIn)
        {
            PaginadorDto<PeliculaDto> paginadorDto;

            paginadorDto = await _reglasDeNegocio.ObtenerAsync(paginadorDtoIn);
            
            return Ok(paginadorDto.Lista);
        }

    }
}
