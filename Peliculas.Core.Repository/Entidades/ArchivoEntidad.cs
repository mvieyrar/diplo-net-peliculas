using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Peliculas.Core.Repository.Entidades
{
    public class ArchivoEntidad
    {
        public int Id { get; set; }

        [MaxLength(2048)]
        public string Ruta { get; set; }

        [MaxLength(64)]
        public string NombreDelArchivo { get; set; }

        [MaxLength(64)]
        public string TipoDeArchivo { get; set; }

        [ForeignKey(nameof(PeliculaEntidad))]
        public int PeliculaId { get; set; }

        public virtual PeliculaEntidad Pelicula { get; set; }
        public string StoreId { get; set; }
    }


}
