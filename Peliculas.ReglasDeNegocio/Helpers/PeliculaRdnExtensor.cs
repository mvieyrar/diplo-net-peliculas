using Microsoft.Extensions.DependencyInjection;
using Peliculas.AlmacenDeArchivos;
using Peliculas.Core.Interfaces;
using Peliculas.Core.Repository.Interfaces;
using Peliculas.ReglasDeNegocio.Reglas;
using Peliculas.Repositorios.MongoDb.Helpers;

namespace Peliculas.ReglasDeNegocio.Helpers
{
    public static class PeliculaRdnExtensor
    {
        public static void AgregarReglasDeNegocio(this IServiceCollection services)
        {
            services.AgregarRepositorioMongoDb();
            services.AddScoped<PeliculaRdn>();
            services.AddScoped<IPeliculaAlmacen, PeliculaAlmacen>();
            services.AddScoped<IPeliculaReglasDeNegocio, PeliculaRdn>();
            //services.AddScoped<IPeliculaRepositorio, PeliculaRepositorio>();
        }
    }
}