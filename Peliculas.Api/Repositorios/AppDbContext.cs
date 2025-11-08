using Microsoft.EntityFrameworkCore;
using Peliculas.Api.Entidades;

namespace Peliculas.Api.Repositorios
{
    public class AppDbContext : DbContext
    {
        private readonly string _connectionString;

        public DbSet<PeliculaEntidad>   Pelicula { get; set; }

        public AppDbContext(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("PeliculaDB");
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(_connectionString);
           base.OnConfiguring(optionsBuilder);
        }
    }
}
