using Microsoft.EntityFrameworkCore;
using Peliculas.Core.Repository.Entidades;
using Peliculas.Core.Repository.Interfaces;
using Peliculas.Repositorios.Sql.Contexts;
namespace Peliculas.Repositorios.Sql
{
    public class PeliculaRepositorio : IPeliculaRepositorio
    {
        private readonly AppDbContext _appContext;

        public PeliculaRepositorio(AppDbContext appContext)
        {
            _appContext = appContext;
        }

        public async Task ActualizarAsync(PeliculaEntidad pelicula)
        {
            _appContext.Pelicula.Update(pelicula);
            await _appContext.SaveChangesAsync();
        }

        public async Task<int> AgregarAsync(PeliculaEntidad pelicula)
        {
            _appContext.Pelicula.Add(pelicula);
            await _appContext.SaveChangesAsync();

            return pelicula.Id;
        }

        public async Task<List<PeliculaEntidad>> ObtenerAsync(Paginador paginador)
        {

            IQueryable<PeliculaEntidad> query;

            if (string.IsNullOrEmpty(paginador.Busqueda))
                query = _appContext.Pelicula.AsQueryable();
            else
                query = _appContext.Pelicula.Where(x => x.Titulo.Contains(paginador.Busqueda) || x.Sinopsis.Contains(paginador.Busqueda)).AsQueryable();

            // Total de registros
            paginador.TotalFiltrados = await query.CountAsync();
            paginador.Total = await _appContext.Pelicula.CountAsync();

            // Datos paginados
            var productos = await query
                .OrderBy(p => p.Id)
                .Skip((paginador.PaginaActual - 1) * paginador.RegistrosPorPagina)
                .Take(paginador.RegistrosPorPagina)
                .ToListAsync();

            return productos;
        }

        public async Task<PeliculaEntidad> ObtenerPorIdAsync(string peliculaId)
        {
            if (int.TryParse(peliculaId, out var id))
                return await _appContext.Pelicula.Include(x=> x.Archivo).Where(x => x.Id == id).FirstOrDefaultAsync();
            else
                return await _appContext.Pelicula.Include(x => x.Archivo).Where(x => x.Encodedkey == peliculaId).FirstOrDefaultAsync();
        }
    }
}
