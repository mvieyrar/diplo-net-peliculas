using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Peliculas.Api.Entidades
{
    public class PeliculaEntidad
    {
        //[JsonIgnore]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Titulo { get; set; }

        [MaxLength(250)]
        public string Sinopsis { get; set; }

        //[JsonIgnore]
        public bool Vista { get; set; } = false;

        //[JsonIgnore]
        public DateTime FechaDeRegistro { get; set; } = DateTime.Now;
    }
}
