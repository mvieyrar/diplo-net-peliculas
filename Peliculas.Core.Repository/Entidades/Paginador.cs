namespace Peliculas.Core.Repository.Entidades
{
    public class Paginador
    {
        public int PaginaActual { get; set; } = 1;

        public int RegistrosPorPagina { get; set; } = 10;

        public string Busqueda { get; set; }

        public int Total { get; set; }

        public int TotalFiltrados { get; set; }
    }
}
