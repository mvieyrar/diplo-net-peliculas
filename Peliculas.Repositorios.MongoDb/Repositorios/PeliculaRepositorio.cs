using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using Peliculas.Core.Repository.Entidades;
using Peliculas.Core.Repository.Interfaces;

namespace Peliculas.Repositorios.MongoDb.Repositorios
{
    public class PeliculaRepositorio : IPeliculaRepositorio
    {
        protected readonly IMongoDatabase _mongoDatabase;
        private readonly IMongoCollection<PeliculaEntidad> _collection;
        public PeliculaRepositorio(IConfiguration configurations)
        {
            var conectionString = configurations.GetConnectionString("MongoDb");
            var mongoClient = new MongoClient(conectionString);
            var nombreDeLaDb = conectionString.Split("/").Last().Split("?").First();
            _mongoDatabase = mongoClient.GetDatabase(nombreDeLaDb);
            _collection = _mongoDatabase.GetCollection<PeliculaEntidad>("Peliculas");
        }

        public async Task ActualizarAsync(PeliculaEntidad item)
        => await _collection.ReplaceOneAsync(x => x._id == item._id, item);

        public async Task<int> AgregarAsync(PeliculaEntidad item)
        {
            item.Id = (int)await _collection.CountDocumentsAsync(_ => true) + 1;
            await _collection.InsertOneAsync(item);

            return item.Id;
        }

        public async Task<List<PeliculaEntidad>> ObtenerAsync(Paginador paginador)
        {
            List<PeliculaEntidad> entidades;
            FilterDefinition<PeliculaEntidad> filter;

            if(string.IsNullOrEmpty(paginador.Busqueda))
                filter = Builders<PeliculaEntidad>.Filter.Where(_=> true);
            else
            {
                filter = Builders<PeliculaEntidad>.Filter
                    .Where(x=> 
                        x.Titulo.ToLower().Contains(paginador.Busqueda) ||
                        x.Sinopsis.ToLower().Contains(paginador.Busqueda)
                    );
            }
            entidades = await _collection.Find(filter)
                .Skip((paginador.PaginaActual -1) * paginador.RegistrosPorPagina)
                .Limit(paginador.RegistrosPorPagina)
                .ToListAsync();
            paginador.TotalFiltrados = (int)await _collection.Find(filter).CountDocumentsAsync();
            paginador.Total = (int)await _collection.CountDocumentsAsync(_=> true);

            return entidades;
        }

        public async Task<PeliculaEntidad> ObtenerPorIdAsync(string idEncodedKey)
        {
            PeliculaEntidad entidad;

            if (int.TryParse(idEncodedKey, out int id))
                entidad = await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
            else
                entidad = await _collection.Find(x => x.Encodedkey == idEncodedKey).FirstOrDefaultAsync();

            return entidad;
        }
    }
}
