using Peliculas.Core.Repository.Entidades;
using Peliculas.Core.Repository.Interfaces;

namespace Peliculas.AlmacenDeArchivos
{
    public class PeliculaAlmacen : IPeliculaAlmacen
    {
        public Task<RespuestaStore> AgregarAsync(ArchivoInventario archivoInventario)
        {
            throw new NotImplementedException();
        }

        public Task BorrarAsync(string rutaDelArchivo)
        {
            throw new NotImplementedException();
        }

        public Task<byte[]> ObtenerAsync(string ruta)
        {
            throw new NotImplementedException();
        }
    }
}
