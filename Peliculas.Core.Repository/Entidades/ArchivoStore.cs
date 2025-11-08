using Microsoft.AspNetCore.Http;

namespace Peliculas.Core.Repository.Entidades
{
    public class ArchivoInventario
    {
        public string NombreDelArchivo { get; set; }

        public byte[] Bytes { get; set; }

        public IFormFile FormFile { get; set; }
    }

    public class RespuestaStore
    {
        public string Id { get; set; }

        public string Ruta { get; set; }
    }
}
