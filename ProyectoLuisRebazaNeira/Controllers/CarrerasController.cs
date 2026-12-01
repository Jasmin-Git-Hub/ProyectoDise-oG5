
using ProyectoLuisRebazaNeira.Data;
using ProyectoLuisRebazaNeira.Models;
using ProyectoLuisRebazaNeira.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ProyectoLuisRebazaNeira.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class CarrerasController : Controller
    {
        private readonly AppDbContext _appDbContext;

        public CarrerasController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }


        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var carreras = await _appDbContext.Carreras
                .OrderBy(c => c.NombreCarrera)
                .ToListAsync();

            return View(carreras);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(CarreraVM carreraVM)
        {
            if (!ModelState.IsValid)
            {
                return View(carreraVM);
            }

            string nombreCarrera = carreraVM.NombreCarrera.Trim();

            bool existe = await _appDbContext.Carreras
                .AnyAsync(c => c.NombreCarrera == nombreCarrera);

            if (existe)
            {
                ModelState.AddModelError(
                    "NombreCarrera",
                    "Ya existe una carrera con ese nombre."
                );

                return View(carreraVM);
            }

            Carrera carrera = new Carrera
            {
                NombreCarrera = nombreCarrera,
                DescripcionCarrera = carreraVM.DescripcionCarrera.Trim(),
                Activa = true
            };

            _appDbContext.Carreras.Add(carrera);

            await _appDbContext.SaveChangesAsync();

            TempData["Mensaje"] = "Carrera registrada correctamente.";

            return RedirectToAction("Index");
        }


        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            Carrera? carrera = await _appDbContext.Carreras
                .FirstOrDefaultAsync(c => c.IdCarrera == id);

            if (carrera == null)
            {
                return NotFound();
            }

            CarreraVM carreraVM = new CarreraVM
            {
                IdCarrera = carrera.IdCarrera,
                NombreCarrera = carrera.NombreCarrera,
                DescripcionCarrera = carrera.DescripcionCarrera
            };

            return View(carreraVM);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, CarreraVM carreraVM)
        {
            if (id != carreraVM.IdCarrera)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(carreraVM);
            }

            Carrera? carrera = await _appDbContext.Carreras
                .FirstOrDefaultAsync(c => c.IdCarrera == id);

            if (carrera == null)
            {
                return NotFound();
            }

            string nombreCarrera = carreraVM.NombreCarrera.Trim();

            bool existe = await _appDbContext.Carreras
                .AnyAsync(c =>
                    c.NombreCarrera == nombreCarrera &&
                    c.IdCarrera != id);

            if (existe)
            {
                ModelState.AddModelError(
                    "NombreCarrera",
                    "Ya existe otra carrera con ese nombre."
                );

                return View(carreraVM);
            }

            carrera.NombreCarrera = nombreCarrera;
            carrera.DescripcionCarrera = carreraVM.DescripcionCarrera.Trim();

            await _appDbContext.SaveChangesAsync();

            TempData["Mensaje"] = "Carrera actualizada correctamente.";

            return RedirectToAction("Index");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Desactivar(int id)
        {
            Carrera? carrera = await _appDbContext.Carreras
                .FirstOrDefaultAsync(c => c.IdCarrera == id);

            if (carrera == null)
            {
                return NotFound();
            }

            carrera.Activa = false;

            await _appDbContext.SaveChangesAsync();

            TempData["Mensaje"] = "Carrera desactivada correctamente.";

            return RedirectToAction("Index");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activar(int id)
        {
            Carrera? carrera = await _appDbContext.Carreras
                .FirstOrDefaultAsync(c => c.IdCarrera == id);

            if (carrera == null)
            {
                return NotFound();
            }

            carrera.Activa = true;

            await _appDbContext.SaveChangesAsync();

            TempData["Mensaje"] = "Carrera activada correctamente.";

            return RedirectToAction("Index");
        }
    }
}
