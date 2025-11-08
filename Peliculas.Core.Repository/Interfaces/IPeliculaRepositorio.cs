using Peliculas.Core.Repository.Entidades;

namespace Peliculas.Core.Repository.Interfaces
{
    /// <summary>
    /// 
    /// </summary>
    public interface IPeliculaRepositorio
    {
        /// <summary>
        /// Agregar Pelicula
        /// </summary>
        /// <param name="pelicula"></param>
        /// <param name="archivo"></param>
        /// <returns></returns>
        Task<int> AgregarAsync(PeliculaEntidad pelicula);


        /// <summary>
        /// Obtine la pelicula por id o encodedkey
        /// </summary>
        /// <param name="peliculaId"></param>
        /// <returns></returns>
        Task<PeliculaEntidad> ObtenerPorIdAsync(string peliculaId);

        /// <summary>
        /// Paginada de las peliculas
        /// </summary>
        /// <param name="paginador"></param>
        /// <returns></returns>
        Task<List<PeliculaEntidad>> ObtenerAsync(Paginador paginador);

        /// <summary>
        /// Actulizar registro de pelicula
        /// </summary>
        /// <param name="pelicula"></param>
        /// <returns></returns>
        Task ActualizarAsync(PeliculaEntidad pelicula);
    }
}
