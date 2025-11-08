using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Peliculas.Core.Repository.Entidades;

namespace Peliculas.Repositorios.Sql.Contexts
{
    public class AppDbContext: DbContext
    {
        private readonly string _connectionString;

        public DbSet<PeliculaEntidad> Pelicula { get; set; }
        public DbSet<ArchivoEntidad> Archivo { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
      : base(options)
        {

        }

        public AppDbContext()
        {
            _connectionString = "Server=localhost;Database=test;User Id=sa;Password=Macross#2012; TrustServerCertificate=True;";
        }

        public AppDbContext(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("PeliculaDB");
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(_connectionString);
            }
            base.OnConfiguring(optionsBuilder);

        }

    }
}
