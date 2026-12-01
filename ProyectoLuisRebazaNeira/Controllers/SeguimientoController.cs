
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoLuisRebazaNeira.Data;
using ProyectoLuisRebazaNeira.ViewModels;

namespace ProyectoLuisRebazaNeira.Controllers
{
    [AllowAnonymous]
    public class SeguimientoController : Controller
    {
        private readonly AppDbContext _context;

        public SeguimientoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new SeguimientoVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(SeguimientoVM seguimientoVM)
        {
            if (!ModelState.IsValid)
            {
                return View(seguimientoVM);
            }

            string codigo = seguimientoVM.CodigoSeguimiento
                .Trim()
                .ToUpperInvariant();

            string correo = seguimientoVM.CorreoContacto.Trim();

            string correoNormalizado = correo.ToLowerInvariant();

            seguimientoVM.CodigoSeguimiento = codigo;
            seguimientoVM.CorreoContacto = correo;
            seguimientoVM.BusquedaRealizada = true;

            if (codigo.StartsWith("CONS-") &&
                int.TryParse(codigo.Substring(5), out int idConsulta) &&
                idConsulta > 0)
            {
                seguimientoVM.Consulta = await _context.Consultas
                    .AsNoTracking()
                    .Include(c => c.RespuestaConsultas)
                        .ThenInclude(r => r.Usuario)
                    .FirstOrDefaultAsync(c =>
                        c.IdConsulta == idConsulta &&
                        c.CorreoContacto.ToLower() == correoNormalizado);
            }
            else if (codigo.StartsWith("CITA-"))
            {
                seguimientoVM.Cita = await _context.Citas
                    .AsNoTracking()
                    .Include(c => c.TipoCita)
                    .Include(c => c.HorarioAtencion)
                        .ThenInclude(h => h.Usuario)
                    .FirstOrDefaultAsync(c =>
                        c.CodigoSeguimiento == codigo &&
                        c.CorreoContacto.ToLower() == correoNormalizado);
            }
            else
            {
                seguimientoVM.Mensaje =
                    "El código ingresado no tiene un formato válido.";

                return View(seguimientoVM);
            }

            if (seguimientoVM.Consulta == null &&
                seguimientoVM.Cita == null)
            {
                seguimientoVM.Mensaje =
                    "No encontramos un registro con el código y correo proporcionados. Verifique los datos e inténtelo nuevamente.";
            }

            return View(seguimientoVM);
        }
    }
}
