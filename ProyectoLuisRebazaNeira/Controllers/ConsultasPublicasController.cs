
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoLuisRebazaNeira.Data;
using ProyectoLuisRebazaNeira.Models;
using ProyectoLuisRebazaNeira.ViewModels;

namespace ProyectoLuisRebazaNeira.Controllers
{
    [AllowAnonymous]
    public class ConsultasPublicasController : Controller
    {
        private readonly AppDbContext _context;

        public ConsultasPublicasController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Crear()
        {
            return View(new ConsultaVM());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(ConsultaVM consultaVM)
        {
            if (!ModelState.IsValid)
            {
                return View(consultaVM);
            }

            int? idUsuario = null;

            if (User.Identity?.IsAuthenticated == true)
            {
                string? idUsuarioClaim =
                    User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (int.TryParse(idUsuarioClaim, out int idUsuarioAutenticado))
                {
                    bool usuarioActivo = await _context.Usuarios
                        .AsNoTracking()
                        .AnyAsync(u =>
                            u.IdUsuario == idUsuarioAutenticado &&
                            u.Activo);

                    if (usuarioActivo)
                    {
                        idUsuario = idUsuarioAutenticado;
                    }
                }
            }

            var consulta = new Consulta
            {
                Asunto = consultaVM.Asunto.Trim(),
                Descripcion = consultaVM.Descripcion.Trim(),
                NombreContacto = consultaVM.NombreContacto.Trim(),
                CorreoContacto = consultaVM.CorreoContacto.Trim(),

                TelefonoContacto = string.IsNullOrWhiteSpace(
                    consultaVM.TelefonoContacto)
                    ? null
                    : consultaVM.TelefonoContacto.Trim(),

                FechaRegistro = DateTime.Now,
                Estado = "Pendiente",
                IdUsuario = idUsuario
            };

            _context.Consultas.Add(consulta);

            await _context.SaveChangesAsync();

            string codigoSeguimiento =
                $"CONS-{consulta.IdConsulta:D6}";

            TempData["MensajeExito"] =
                "Tu consulta se registró correctamente.";

            TempData["CodigoSeguimiento"] = codigoSeguimiento;

            return RedirectToAction(nameof(Crear));
        }
    }
}
