
using ProyectoLuisRebazaNeira.Data;
using ProyectoLuisRebazaNeira.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ProyectoLuisRebazaNeira.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class TipoCitaController : Controller
    {
        private readonly AppDbContext _appDbContext;

        public TipoCitaController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }


        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var tiposCita = await _appDbContext.TiposCita
                .AsNoTracking()
                .OrderBy(tc => tc.Nombre)
                .ToListAsync();

            return View(tiposCita);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View(new TipoCita());
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(TipoCita tipoCita)
        {
            tipoCita.Nombre = (tipoCita.Nombre ?? string.Empty).Trim();

            tipoCita.Descripcion =
                string.IsNullOrWhiteSpace(tipoCita.Descripcion)
                ? null
                : tipoCita.Descripcion.Trim();

            if (!ModelState.IsValid)
            {
                return View(tipoCita);
            }

            bool existe = await _appDbContext.TiposCita
                .AnyAsync(tc => tc.Nombre == tipoCita.Nombre);

            if (existe)
            {
                ModelState.AddModelError(
                    "Nombre",
                    "Ya existe un tipo de cita con ese nombre."
                );

                return View(tipoCita);
            }

            tipoCita.Activo = true;

            _appDbContext.TiposCita.Add(tipoCita);

            await _appDbContext.SaveChangesAsync();


            TempData["Mensaje"] =
                "El tipo de cita fue registrado correctamente.";

            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            TipoCita? tipoCita = await _appDbContext.TiposCita
                .FirstOrDefaultAsync(tc => tc.IdTipoCita == id);


            if (tipoCita == null)
            {
                return NotFound();
            }

            return View(tipoCita);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(TipoCita tipoCita)
        {
            tipoCita.Nombre = (tipoCita.Nombre ?? string.Empty).Trim();

            tipoCita.Descripcion =
                string.IsNullOrWhiteSpace(tipoCita.Descripcion)
                ? null
                : tipoCita.Descripcion.Trim();

            if (!ModelState.IsValid)
            {
                return View(tipoCita);
            }

            TipoCita? tipoExistente = await _appDbContext.TiposCita
                .FirstOrDefaultAsync(tc =>
                    tc.IdTipoCita == tipoCita.IdTipoCita);


            if (tipoExistente == null)
            {
                return NotFound();
            }

            bool existe = await _appDbContext.TiposCita
                .AnyAsync(tc =>
                    tc.Nombre == tipoCita.Nombre &&
                    tc.IdTipoCita != tipoCita.IdTipoCita);


            if (existe)
            {
                ModelState.AddModelError(
                    "Nombre",
                    "Ya existe otro tipo de cita con ese nombre."
                );

                return View(tipoCita);
            }

            tipoExistente.Nombre = tipoCita.Nombre;

            tipoExistente.Descripcion = tipoCita.Descripcion;

            tipoExistente.DuracionMinutos = tipoCita.DuracionMinutos;

            tipoExistente.PermitePresencial =
                tipoCita.PermitePresencial;

            tipoExistente.PermiteVirtual =
                tipoCita.PermiteVirtual;

            await _appDbContext.SaveChangesAsync();


            TempData["Mensaje"] =
                "El tipo de cita fue actualizado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            TipoCita? tipoCita = await _appDbContext.TiposCita
                .FirstOrDefaultAsync(tc => tc.IdTipoCita == id);


            if (tipoCita == null)
            {
                return NotFound();
            }


            tipoCita.Activo = !tipoCita.Activo;

            await _appDbContext.SaveChangesAsync();


            TempData["Mensaje"] = tipoCita.Activo
                ? "El tipo de cita fue activado correctamente."
                : "El tipo de cita fue desactivado correctamente.";


            return RedirectToAction(nameof(Index));
        }
    }
}
