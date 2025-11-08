using Microsoft.AspNetCore.Http;
using Peliculas.Core.Repository.Entidades;

namespace Peliculas.Core.Repository.Interfaces
{
    public interface IPeliculaAlmacen
    {
        Task<RespuestaStore> AgregarAsync(ArchivoInventario archivoInventario);

        Task BorrarAsync(string rutaDelArchivo);
        Task<byte[]> ObtenerAsync(string ruta);
    }
}
