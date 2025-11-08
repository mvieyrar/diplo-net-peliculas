using Peliculas.Core.Dtos;
using Peliculas.Core.Repository.Entidades;

namespace Peliculas.ReglasDeNegocio.Helpers
{
    internal static class PeliculaMapeador
    {
        public static PeliculaDto ToDto(this PeliculaEntidad entidad) => entidad is null ? null : new PeliculaDto
        {
            Encodedkey = entidad.Encodedkey,
            FechaDeRegistro = entidad.FechaDeRegistro,
            Id = entidad.Id,
            Sinopsis = entidad.Sinopsis,
            Titulo = entidad.Titulo,    
            Trailer = entidad.Trailer            
        };

        public static List<PeliculaDto> ToDtos(this List<PeliculaEntidad> entidades) => entidades.Select(x => x.ToDto()).ToList();

        public static PeliculaEntidad ToEntity(this PeliculaDtoIn dto)
        {
            PeliculaEntidad entidad;

            entidad = new PeliculaEntidad
            {
                Encodedkey = dto.Encodedkey,
                FechaDeRegistro = DateTime.Now,
                Sinopsis = dto.Sinopsis,
                Titulo = dto.Titulo,
                Trailer = dto.Trailer
            };
            return entidad;
        }
    }
}
