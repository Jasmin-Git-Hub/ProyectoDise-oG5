
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoLuisRebazaNeira.Data;
using ProyectoLuisRebazaNeira.Models;
using ProyectoLuisRebazaNeira.ViewModels;

namespace ProyectoLuisRebazaNeira.Controllers
{
    [Authorize(Roles = "Administrador,Personal Administrativo")]
    public class ConsultasController : Controller
    {
        private readonly AppDbContext _context;

        public ConsultasController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var consultas = await _context.Consultas
                .AsNoTracking()
                .OrderByDescending(c => c.FechaRegistro)
                .ToListAsync();

            return View(consultas);
        }

        [HttpGet]
        public async Task<IActionResult> Detalle(int id)
        {
            var consulta = await _context.Consultas
                .AsNoTracking()
                .Include(c => c.Usuario)
                .Include(c => c.RespuestaConsultas)
                    .ThenInclude(r => r.Usuario)
                .FirstOrDefaultAsync(c => c.IdConsulta == id);

            if (consulta == null)
            {
                return NotFound();
            }

            return View(consulta);
        }

        [HttpGet]
        public async Task<IActionResult> Responder(int id)
        {
            var consulta = await _context.Consultas
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdConsulta == id);

            if (consulta == null)
            {
                return NotFound();
            }

            ViewData["AsuntoConsulta"] = consulta.Asunto;

            return View(new RespuestaConsultaVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Responder(
            int id, RespuestaConsultaVM respuestaVM)
        {
            var consulta = await _context.Consultas
                .FirstOrDefaultAsync(c => c.IdConsulta == id);

            if (consulta == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                ViewData["AsuntoConsulta"] = consulta.Asunto;
                return View(respuestaVM);
            }
            string? idUsuarioClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(idUsuarioClaim, out int idUsuario))
            {
                return Forbid();
            }
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u =>
                    u.IdUsuario == idUsuario && u.Activo);

            if (usuario == null)
            {
                return Forbid();
            }

            var respuesta = new RespuestaConsulta
            {
                Contenido = respuestaVM.Contenido.Trim(),
                FechaRespuesta = DateTime.Now,
                IdConsulta = consulta.IdConsulta,
                IdUsuario = usuario.IdUsuario
            };

            _context.RespuestasConsultas.Add(respuesta);

            consulta.Estado = "Respondida";

            await _context.SaveChangesAsync();

            TempData["MensajeExito"] =
                "La respuesta se registró correctamente.";

            return RedirectToAction(
                nameof(Detalle),
                new { id = consulta.IdConsulta });
        }
    }
}
