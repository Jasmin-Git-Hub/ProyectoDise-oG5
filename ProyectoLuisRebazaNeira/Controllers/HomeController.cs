
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoLuisRebazaNeira.Data;
using ProyectoLuisRebazaNeira.Models;
using System.Diagnostics;

namespace ProyectoLuisRebazaNeira.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _appDbContext;

        public HomeController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<IActionResult> Index()
        {
            var carreras = await _appDbContext.Carreras
                .AsNoTracking()
                .Where(c => c.Activa)
                .OrderBy(c => c.IdCarrera)
                .ToListAsync();

            return View(carreras);
        }


        [HttpGet]
        public async Task<IActionResult> DetalleCarrera(int id)
        {
            var carrera = await _appDbContext.Carreras
                .AsNoTracking()
                .FirstOrDefaultAsync(c =>
                    c.IdCarrera == id && c.Activa);

            if (carrera == null)
            {
                return NotFound();
            }

            return View(carrera);
        }


        public IActionResult Privacy()
        {
            return View();
        }


        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}
