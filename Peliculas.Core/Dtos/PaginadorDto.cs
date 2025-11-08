using System.ComponentModel;

namespace Peliculas.Core.Dtos
{
    public class PaginadorDtoIn
    {
        [DefaultValue(1)]
        public int PaginaActual { get; set; } = 1;

        [DefaultValue(10)]
        public int RegistrosPorPagina { get; set; } = 10;

        public string Busqueda { get; set; }        
    }

    public class PaginadorDto<T>: PaginadorDtoIn
    {
        public int Total { get; set; }

        public int TotalFiltrados { get; set; }

        public List<T> Lista { get; set; }

        public int TotalPaginas
        {
            get
            {
                return (int)Math.Ceiling((double)Total / RegistrosPorPagina);
            }
        }
    }
}