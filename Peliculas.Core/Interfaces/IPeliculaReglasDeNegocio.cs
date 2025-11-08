using Peliculas.Core.Dtos;

namespace Peliculas.Core.Interfaces
{
    public interface IPeliculaReglasDeNegocio
    {
        Task<IdDto> AgregarAsync(PeliculaDtoIn pelicula);

        Task ActualizarAsync(string peliculaId, PeliculaDtoUpd pelicula);

        Task<PaginadorDto<PeliculaDto>> ObtenerAsync(PaginadorDtoIn paginador);

        Task<PeliculaDto> ObtenerAsync(string peliculaId);

        Task<byte[]> ObtenerBytesAsync(string peliculaId);
    }
}
