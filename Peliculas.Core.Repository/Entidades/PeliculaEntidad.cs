using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Peliculas.Core.Repository.Entidades
{
    public class PeliculaEntidad
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string _id { get; set; }

        public int Id { get; set; }

        [MaxLength(64)]
        public string Encodedkey { get; set; }

        [MaxLength(64)]
        public string Titulo { get; set; }

        [MaxLength(1024)]
        public string Sinopsis { get; set; }


        [MaxLength(1024)]
        public string Trailer { get; set; }

        public bool Vista { get; set; }= false;

        public DateTime FechaDeRegistro { get; set; } = DateTime.Now;

        public ArchivoEntidad Archivo { get; set; }        
    }
}
