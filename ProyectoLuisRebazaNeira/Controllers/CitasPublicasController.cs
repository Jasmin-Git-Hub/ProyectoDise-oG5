
using ProyectoLuisRebazaNeira.Data;
using ProyectoLuisRebazaNeira.Models;
using ProyectoLuisRebazaNeira.ViewModels;
using ProyectoLuisRebazaNeira.Services;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

using System.Data;
using System.Security.Claims;

namespace ProyectoLuisRebazaNeira.Controllers
{
    [AllowAnonymous]
    public class CitasPublicasController : Controller
    {
        private readonly AppDbContext _appDbContext;
        private readonly CitaDisponibilidadService _citaDisponibilidadService;

        public CitasPublicasController(
            AppDbContext appDbContext,
            CitaDisponibilidadService citaDisponibilidadService)
        {
            _appDbContext = appDbContext;
            _citaDisponibilidadService = citaDisponibilidadService;
        }


        private async Task CargarTiposCita(CitaVM citaVM)
        {
            var tiposCita = await _appDbContext.TiposCita
                .AsNoTracking()
                .Where(tc => tc.Activo)
                .OrderBy(tc => tc.Nombre)
                .ToListAsync();

            citaVM.TiposCita = tiposCita
                .Select(tc => new SelectListItem
                {
                    Value = tc.IdTipoCita.ToString(),
                    Text = tc.Nombre
                })
                .ToList();
        }


        private async Task<string> GenerarCodigoSeguimiento()
        {
            string codigo;

            do
            {
                string identificador = Guid.NewGuid().ToString("N");

                codigo = "CITA-" +
                    identificador.Substring(0, 12).ToUpperInvariant();

            }
            while (await _appDbContext.Citas
                .AnyAsync(c => c.CodigoSeguimiento == codigo));

            return codigo;
        }


        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            CitaVM citaVM = new CitaVM
            {
                FechaPreferida = DateTime.Today
            };

            await CargarTiposCita(citaVM);

            return View(citaVM);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(CitaVM citaVM)
        {
            await CargarTiposCita(citaVM);

            if (!ModelState.IsValid)
            {
                return View(citaVM);
            }

            DateTime fechaSeleccionada = citaVM.FechaPreferida!.Value.Date;

            if (fechaSeleccionada < DateTime.Today)
            {
                ModelState.AddModelError(
                    "FechaPreferida",
                    "No puede seleccionar una fecha anterior al día actual."
                );

                return View(citaVM);
            }

            await using var transaccion =
                await _appDbContext.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable
                );

            try
            {
                TipoCita? tipoCita = await _appDbContext.TiposCita
                    .AsNoTracking()
                    .FirstOrDefaultAsync(tc =>
                        tc.IdTipoCita == citaVM.IdTipoCita &&
                        tc.Activo);

                if (tipoCita == null)
                {
                    await transaccion.RollbackAsync();

                    ModelState.AddModelError(
                        "IdTipoCita",
                        "El tipo de cita seleccionado no está disponible."
                    );

                    return View(citaVM);
                }

                bool modalidadPermitida =
                    (citaVM.Modalidad == "Presencial" &&
                     tipoCita.PermitePresencial) ||

                    (citaVM.Modalidad == "Virtual" &&
                     tipoCita.PermiteVirtual);


                if (!modalidadPermitida)
                {
                    await transaccion.RollbackAsync();

                    ModelState.AddModelError(
                        "Modalidad",
                        "El tipo de cita seleccionado no permite esa modalidad."
                    );

                    return View(citaVM);
                }

                int? idUsuario = null;

                if (User.Identity?.IsAuthenticated == true)
                {
                    string? idUsuarioClaim = User.FindFirst(
                        ClaimTypes.NameIdentifier
                    )?.Value;


                    if (!int.TryParse(idUsuarioClaim, out int idActual))
                    {
                        await transaccion.RollbackAsync();

                        ModelState.AddModelError(
                            string.Empty,
                            "No se pudo identificar tu cuenta."
                        );

                        return View(citaVM);
                    }

                    bool usuarioActivo = await _appDbContext.Usuarios
                        .AnyAsync(u =>
                            u.IdUsuario == idActual &&
                            u.Activo);


                    if (!usuarioActivo)
                    {
                        await transaccion.RollbackAsync();

                        ModelState.AddModelError(
                            string.Empty,
                            "La cuenta asociada no se encuentra activa."
                        );

                        return View(citaVM);
                    }

                    idUsuario = idActual;
                }

                var disponibilidad =
                    await _citaDisponibilidadService.BuscarHorarioDisponibleAsync(
                        fechaSeleccionada,
                        citaVM.Modalidad,
                        tipoCita.DuracionMinutos
                    );

                if (disponibilidad.Horario == null ||
                    disponibilidad.FechaHora == null)
                {
                    await transaccion.RollbackAsync();

                    ModelState.AddModelError(
                        string.Empty,
                        "No hay horarios disponibles para la fecha seleccionada. Por favor, elija otro día."
                    );

                    return View(citaVM);
                }

                string codigoSeguimiento =
                    await GenerarCodigoSeguimiento();

                DateTime fechaHoraAsignada =
                    disponibilidad.FechaHora.Value;

                Cita cita = new Cita
                {
                    CodigoSeguimiento = codigoSeguimiento,

                    IdTipoCita = tipoCita.IdTipoCita,

                    IdHorario = disponibilidad.Horario.IdHorario,

                    IdUsuario = idUsuario,

                    NombreContacto = citaVM.NombreContacto.Trim(),

                    CorreoContacto = citaVM.CorreoContacto.Trim(),

                    TelefonoContacto =
                        string.IsNullOrWhiteSpace(citaVM.TelefonoContacto)
                        ? null
                        : citaVM.TelefonoContacto.Trim(),

                    Motivo = citaVM.Motivo.Trim(),

                    Modalidad = citaVM.Modalidad,

                    FechaHoraProgramada = fechaHoraAsignada,

                    DuracionMinutos = tipoCita.DuracionMinutos,

                    Estado = "Confirmada",

                    EnlaceVirtual = null,

                    FechaRegistro = DateTime.Now
                };

                HistorialCita historial = new HistorialCita
                {
                    Cita = cita,

                    EstadoAnterior = null,

                    EstadoNuevo = "Confirmada",

                    FechaHoraAnterior = null,

                    FechaHoraNueva = fechaHoraAsignada,

                    ModalidadAnterior = null,

                    ModalidadNueva = citaVM.Modalidad,

                    DuracionAnterior = null,

                    DuracionNueva = tipoCita.DuracionMinutos,

                    IdHorarioAnterior = null,

                    IdHorarioNuevo = disponibilidad.Horario.IdHorario,

                    FechaCambio = DateTime.Now,

                    Observacion =
                        "La cita fue asignada automáticamente por el sistema.",

                    OrigenCambio = "Sistema",

                    IdUsuario = null
                };

                _appDbContext.Citas.Add(cita);

                _appDbContext.HistorialCitas.Add(historial);

                await _appDbContext.SaveChangesAsync();

                await transaccion.CommitAsync();

                TempData["Mensaje"] =
                    "Tu cita ha sido registrada y confirmada correctamente.";

                TempData["CodigoSeguimiento"] = codigoSeguimiento;

                TempData["FechaHoraCita"] =
                    fechaHoraAsignada.ToString("dd/MM/yyyy HH:mm");

                TempData["ModalidadCita"] = citaVM.Modalidad;


                return RedirectToAction(nameof(Crear));
            }
            catch (DbUpdateException)
            {
                await transaccion.RollbackAsync();

                ModelState.AddModelError(
                    string.Empty,
                    "No fue posible registrar la cita. Por favor, inténtelo nuevamente."
                );

                return View(citaVM);
            }
        }
    }
}
