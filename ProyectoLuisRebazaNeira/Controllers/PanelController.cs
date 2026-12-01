
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoLuisRebazaNeira.Data;

namespace ProyectoLuisRebazaNeira.Controllers
{
    [Authorize(Roles = "Administrador,Personal Administrativo,Estudiante,Postulante")]
    public class PanelController : Controller
    {
        private readonly AppDbContext _context;

        public PanelController(AppDbContext context)
        {
            _context = context;
        }

        private int? ObtenerIdUsuarioActual()
        {
            string? idUsuarioClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (int.TryParse(idUsuarioClaim, out int idUsuario))
            {
                return idUsuario;
            }

            return null;
        }


        [HttpGet]
        [Authorize(Roles = "Administrador")]
        public IActionResult Index()
        {
            return View();
        }


        [HttpGet]
        [Authorize(Roles = "Personal Administrativo")]
        public async Task<IActionResult> Personal()
        {
            int? idUsuario = ObtenerIdUsuarioActual();

            if (!idUsuario.HasValue)
            {
                return Forbid();
            }

            DateTime hoy = DateTime.Today;
            DateTime manana = hoy.AddDays(1);
            DateTime fechaActual = DateTime.Now;

            ViewBag.ConsultasPendientes =
                await _context.Consultas
                    .AsNoTracking()
                    .CountAsync(c => c.Estado == "Pendiente");

            ViewBag.SolicitudesPendientes =
                await _context.SolicitudesAcademicas
                    .AsNoTracking()
                    .CountAsync(s =>
                        s.Estado == "Registrada" ||
                        s.Estado == "En revisión" ||
                        s.Estado == "Observada");

            ViewBag.CitasHoy =
                await _context.Citas
                    .AsNoTracking()
                    .CountAsync(c =>
                        c.HorarioAtencion.IdUsuario == idUsuario.Value &&
                        c.Estado == "Confirmada" &&
                        c.FechaHoraProgramada >= hoy &&
                        c.FechaHoraProgramada < manana);

            ViewBag.ProximasCitas =
                await _context.Citas
                    .AsNoTracking()
                    .CountAsync(c =>
                        c.HorarioAtencion.IdUsuario == idUsuario.Value &&
                        c.Estado == "Confirmada" &&
                        c.FechaHoraProgramada >= fechaActual);

            return View();
        }


        [HttpGet]
        [Authorize(Roles = "Estudiante")]
        public async Task<IActionResult> Estudiante()
        {
            int? idUsuario = ObtenerIdUsuarioActual();

            if (!idUsuario.HasValue)
            {
                return Forbid();
            }

            ViewBag.TotalSolicitudes =
                await _context.SolicitudesAcademicas
                    .AsNoTracking()
                    .CountAsync(s => s.IdUsuario == idUsuario.Value);

            ViewBag.SolicitudesEnSeguimiento =
                await _context.SolicitudesAcademicas
                    .AsNoTracking()
                    .CountAsync(s =>
                        s.IdUsuario == idUsuario.Value &&
                        (s.Estado == "Registrada" ||
                         s.Estado == "En revisión" ||
                         s.Estado == "Observada"));

            ViewBag.ConsultasPendientes =
                await _context.Consultas
                    .AsNoTracking()
                    .CountAsync(c =>
                        c.IdUsuario == idUsuario.Value &&
                        c.Estado == "Pendiente");

            ViewBag.ProximasCitas =
                await _context.Citas
                    .AsNoTracking()
                    .CountAsync(c =>
                        c.IdUsuario == idUsuario.Value &&
                        c.Estado == "Confirmada" &&
                        c.FechaHoraProgramada >= DateTime.Now);

            return View();
        }


        [HttpGet]
        [Authorize(Roles = "Postulante")]
        public async Task<IActionResult> Postulante()
        {
            int? idUsuario = ObtenerIdUsuarioActual();

            if (!idUsuario.HasValue)
            {
                return Forbid();
            }

            ViewBag.CarrerasActivas =
                await _context.Carreras
                    .AsNoTracking()
                    .CountAsync(c => c.Activa);

            ViewBag.TotalConsultas =
                await _context.Consultas
                    .AsNoTracking()
                    .CountAsync(c => c.IdUsuario == idUsuario.Value);

            ViewBag.ConsultasPendientes =
                await _context.Consultas
                    .AsNoTracking()
                    .CountAsync(c =>
                        c.IdUsuario == idUsuario.Value &&
                        c.Estado == "Pendiente");

            ViewBag.ProximasCitas =
                await _context.Citas
                    .AsNoTracking()
                    .CountAsync(c =>
                        c.IdUsuario == idUsuario.Value &&
                        c.Estado == "Confirmada" &&
                        c.FechaHoraProgramada >= DateTime.Now);

            return View();
        }
    }
}
