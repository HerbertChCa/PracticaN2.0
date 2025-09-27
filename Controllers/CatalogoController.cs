using Microsoft.AspNetCore.Mvc;
using InmoPortal.Data;
using InmoPortal.Models;

namespace InmoPortal.Controllers
{
    public class CatalogoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 5;

        public CatalogoController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(CatalogoFiltroViewModel filtro)
        {
            if (filtro.PrecioMin.HasValue && filtro.PrecioMax.HasValue &&
                filtro.PrecioMin > filtro.PrecioMax)
            {
                ModelState.AddModelError("", "El precio mínimo no puede ser mayor al máximo.");
            }

            var query = _context.Inmuebles.Where(i => i.Activo);

            if (!string.IsNullOrEmpty(filtro.Ciudad))
                query = query.Where(i => i.Ciudad.Contains(filtro.Ciudad));

            if (!string.IsNullOrEmpty(filtro.Tipo))
                query = query.Where(i => i.Tipo.Contains(filtro.Tipo));

            if (filtro.PrecioMin.HasValue)
                query = query.Where(i => i.Precio >= filtro.PrecioMin.Value);

            if (filtro.PrecioMax.HasValue)
                query = query.Where(i => i.Precio <= filtro.PrecioMax.Value);

            if (filtro.Dormitorios.HasValue)
                query = query.Where(i => i.Dormitorios >= filtro.Dormitorios.Value);

            var total = query.Count();
            filtro.TotalPaginas = (int)Math.Ceiling(total / (double)PageSize);
            filtro.Inmuebles = query
                .Skip((filtro.Pagina - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            return View(filtro);
        }

        public IActionResult Detalle(int id)
        {
            var inmueble = _context.Inmuebles.Find(id);
            if (inmueble == null) return NotFound();
            return View(inmueble);
        }

        [HttpPost]
        public IActionResult AgendarVisita(int id)
        {
            var inmueble = _context.Inmuebles.Find(id);
            if (inmueble == null) return NotFound();

            TempData["Mensaje"] = $"Se agendó una visita para el inmueble {inmueble.Titulo}";
            return RedirectToAction("Detalle", new { id });
        }
    }
}
