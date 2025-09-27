using System.ComponentModel.DataAnnotations;

namespace InmoPortal.Models
{
    public class CatalogoFiltroViewModel
    {
        public string? Ciudad { get; set; }
        public string? Tipo { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "El precio mínimo no puede ser negativo")]
        public decimal? PrecioMin { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "El precio máximo no puede ser negativo")]
        public decimal? PrecioMax { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Número inválido")]
        public int? Dormitorios { get; set; }

        public int Pagina { get; set; } = 1;
        public int TotalPaginas { get; set; }

        public IEnumerable<Inmueble> Inmuebles { get; set; } = new List<Inmueble>();
    }
}
