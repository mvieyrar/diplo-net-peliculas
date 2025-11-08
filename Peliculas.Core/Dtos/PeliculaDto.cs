using Microsoft.AspNetCore.Http;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Peliculas.Core.Dtos
{
    public class PeliculaDtoIn
    {
        public string Encodedkey { get; set; } = Guid.NewGuid().ToString();

        [Required(ErrorMessage = "El título es obligatorio")]
        [MaxLength(64)]
        [Display(Name = "Título")]
        public string Titulo { get; set; }
                
        [MaxLength(1024)]
        [Required(ErrorMessage = "El sinopsis es obligatorio")]
        [Display(Name = "Sinopsis")]
        public string Sinopsis { get; set; }

        [Display(Name = "Poster")]
        public IFormFile PosterFormFile { get; set; }

        [MaxLength(1024)]
        public string Trailer { get; set; }
    }

    public class PeliculaDtoUpd
    {
        [Required]
        [MaxLength(64)]
        public string Titulo { get; set; }

        [Required]
        [MaxLength(1024)]
        public string Sinopsis { get; set; }

        public IFormFile PosterFormFile { get; set; }

        [MaxLength(1024)]
        public string Trailer { get; set; }
    }

    public class PeliculaDto
    {
        public int Id { get; set; }

        public string Encodedkey { get; set; }

        [DisplayName("Título")]
        public string Titulo { get; set; }

        public string Sinopsis { get; set; }

        public string Trailer { get; set; }

        [DisplayName("Fecha de registro")]
        public DateTime FechaDeRegistro { get; set; }
    }
}
