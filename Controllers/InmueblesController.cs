using InmoPortal.Data;
using InmoPortal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;

namespace InmoPortal.Controllers
{
    public class InmueblesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IDistributedCache _cache;

        public InmueblesController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager,
            IDistributedCache cache)
        {
            _context = context;
            _userManager = userManager;
            _cache = cache;
        }

        public async Task<IActionResult> Catalogo(string? ciudad, string? tipo, int? precioMin, int? precioMax, int? dormitorios)
        {

            HttpContext.Session.SetString("FiltroCiudad", ciudad ?? "");
            HttpContext.Session.SetString("FiltroTipo", tipo ?? "");
            HttpContext.Session.SetInt32("FiltroPrecioMin", precioMin ?? 0);
            HttpContext.Session.SetInt32("FiltroPrecioMax", precioMax ?? 0);
            HttpContext.Session.SetInt32("FiltroDormitorios", dormitorios ?? 0);

            var cacheKey = $"inmuebles_{ciudad}_{tipo}_{precioMin}_{precioMax}_{dormitorios}";
            var cachedData = await _cache.GetStringAsync(cacheKey);

            List<Inmueble> inmuebles;

            if (!string.IsNullOrEmpty(cachedData))
            {

                inmuebles = JsonConvert.DeserializeObject<List<Inmueble>>(cachedData) ?? new List<Inmueble>();
            }
            else
            {

                inmuebles = await _context.Inmuebles
                    .Where(i => i.Activo &&
                           (string.IsNullOrEmpty(ciudad) || i.Ciudad == ciudad) &&
                           (string.IsNullOrEmpty(tipo) || i.Tipo == tipo) &&
                           (precioMin == null || i.Precio >= precioMin) &&
                           (precioMax == null || i.Precio <= precioMax) &&
                           (dormitorios == null || i.Dormitorios >= dormitorios))
                    .ToListAsync();


                var serialized = JsonConvert.SerializeObject(inmuebles);
                await _cache.SetStringAsync(
                    cacheKey,
                    serialized,
                    new DistributedCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60)
                    });
            }

            return View(inmuebles);
        }


        public async Task<IActionResult> Details(int id)
        {
            var inmueble = await _context.Inmuebles
                .FirstOrDefaultAsync(m => m.Id == id);

            if (inmueble == null)
            {
                return NotFound();
            }


            HttpContext.Session.SetInt32("UltimoInmuebleId", id);
            HttpContext.Session.SetString("UltimoInmuebleTitulo", inmueble.Titulo);

            var reservaActiva = await _context.Reservas
                .AnyAsync(r => r.InmuebleId == id && r.FechaExpiracion > DateTime.Now);

            ViewBag.ReservaActiva = reservaActiva;

            return View(inmueble);
        }
   
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> AgendarVisita(Visita visita)
        {

            if (visita.FechaInicio >= visita.FechaFin)
            {
                ModelState.AddModelError("", "La fecha de inicio debe ser menor a la fecha de fin.");
            }

            if (visita.FechaInicio.Hour < 8 || visita.FechaFin.Hour > 19)
            {
                ModelState.AddModelError("", "Las visitas solo se permiten entre 08:00 y 19:00.");
            }

            bool solapada = await _context.Visitas.AnyAsync(v =>
                v.InmuebleId == visita.InmuebleId &&
                ((visita.FechaInicio >= v.FechaInicio && visita.FechaInicio < v.FechaFin) ||
                 (visita.FechaFin > v.FechaInicio && visita.FechaFin <= v.FechaFin)));

            if (solapada)
            {
                ModelState.AddModelError("", "Ya existe una visita en ese intervalo.");
            }


            if (ModelState.IsValid)
            {
                var userId = _userManager.GetUserId(User);
                if (userId == null)
                {
                    return Unauthorized();
                }

                visita.UsuarioId = userId;
                visita.Estado = "Solicitada";
                _context.Add(visita);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Visita agendada correctamente.";
                return RedirectToAction("Details", new { id = visita.InmuebleId });
            }

            return View(visita);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reservar(int id)
        {
            var inmueble = await _context.Inmuebles.FindAsync(id);
            if (inmueble == null)
            {
                return NotFound();
            }

            bool reservaActiva = await _context.Reservas.AnyAsync(r =>
                r.InmuebleId == id && r.FechaExpiracion > DateTime.Now);

            if (reservaActiva)
            {
                TempData["Error"] = "El inmueble ya tiene una reserva activa.";
                return RedirectToAction("Details", new { id });
            }

            var userId = _userManager.GetUserId(User);
            if (userId == null)
            {
                return Unauthorized();
            }

            var reserva = new Reserva
            {
                InmuebleId = id,
                UsuarioId = userId,
                FechaCreacion = DateTime.Now,
                FechaExpiracion = DateTime.Now.AddHours(48)
            };

            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Reserva creada por 48 horas.";
            return RedirectToAction("Details", new { id });
        }
        
    }
}
