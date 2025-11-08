using Microsoft.AspNetCore.Http;
using Peliculas.Core.Dtos;
using Peliculas.Core.Interfaces;
using Peliculas.Core.Repository.Entidades;
using Peliculas.Core.Repository.Interfaces;
using Peliculas.ReglasDeNegocio.Helpers;

namespace Peliculas.ReglasDeNegocio.Reglas
{
    public class PeliculaRdn : IPeliculaReglasDeNegocio
    {
        private readonly IPeliculaRepositorio _peliculaRepositorio;
        
        public PeliculaRdn(IPeliculaRepositorio peliculaRepositorio)
        {
            this._peliculaRepositorio = peliculaRepositorio;
        }

        public Task ActualizarAsync(string peliculaId, PeliculaDtoUpd pelicula)
        {
            throw new NotImplementedException();
        }

        public async Task<IdDto> AgregarAsync(PeliculaDtoIn pelicula)
        {
            PeliculaEntidad entidad;
            int id;
            IdDto idDto;

            entidad = pelicula.ToEntity();
            id = await _peliculaRepositorio.AgregarAsync(entidad);
            idDto = new IdDto
            {
                EncodedKey = pelicula.Encodedkey,
                Id = id,
                Mensaje = "Datos registrados"
            };

            return idDto;

        }

        public async Task<PaginadorDto<PeliculaDto>>  ObtenerAsync(PaginadorDtoIn paginador)
        {
            List<PeliculaEntidad> entidades;
            PaginadorDto<PeliculaDto> paginadorDto = new PaginadorDto<PeliculaDto>();
            Paginador paginadorEntidad;

            paginadorEntidad = new Paginador
            {
                Busqueda = paginador.Busqueda,
                PaginaActual = paginador.PaginaActual,
                RegistrosPorPagina = paginador.RegistrosPorPagina
            };
            entidades = await _peliculaRepositorio.ObtenerAsync(paginadorEntidad);
            paginadorDto.Lista = entidades.ToDtos();
            paginadorDto.TotalFiltrados = entidades.Count();
            
            return paginadorDto;    
        }

        public Task<PeliculaDto> ObtenerAsync(string peliculaId)
        {
            throw new NotImplementedException();
        }

        public Task<byte[]> ObtenerBytesAsync(string peliculaId)
        {
            throw new NotImplementedException();
        }
    }
}
