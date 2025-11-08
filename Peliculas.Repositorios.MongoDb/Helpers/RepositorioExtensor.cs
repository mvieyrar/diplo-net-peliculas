using Microsoft.Extensions.DependencyInjection;
using Peliculas.Core.Repository.Interfaces;
using Peliculas.Repositorios.MongoDb.Repositorios;

namespace Peliculas.Repositorios.MongoDb.Helpers
{
    public static class RepositorioExtensor
    {
        public static void AgregarRepositorioMongoDb(this IServiceCollection services)
        {
            services.AddScoped<IPeliculaRepositorio,PeliculaRepositorio>();
        }
    }
}
