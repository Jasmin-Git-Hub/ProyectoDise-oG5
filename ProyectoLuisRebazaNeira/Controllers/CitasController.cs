
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoLuisRebazaNeira.Data;
using ProyectoLuisRebazaNeira.Models;
using ProyectoLuisRebazaNeira.Services;
using ProyectoLuisRebazaNeira.ViewModels;
using System.Data;
using System.Security.Claims;

namespace ProyectoLuisRebazaNeira.Controllers
{
    [Authorize(Roles = "Administrador,Personal Administrativo")]
    public class CitasController : Controller
    {
        private readonly AppDbContext _appDbContext;
        private readonly CitaDisponibilidadService _citaDisponibilidadService;
        public CitasController(
            AppDbContext appDbContext,
            CitaDisponibilidadService citaDisponibilidadService)
        {
            _appDbContext = appDbContext;
            _citaDisponibilidadService = citaDisponibilidadService;
        }

        private int? ObtenerIdUsuarioActual()
        {
            string? idUsuario = User.FindFirst(
                ClaimTypes.NameIdentifier
            )?.Value;

            if (int.TryParse(idUsuario, out int id))
            {
                return id;
            }

            return null;
        }


        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var consulta = _appDbContext.Citas
                .Include(c => c.TipoCita)
                .Include(c => c.HorarioAtencion)
                    .ThenInclude(h => h.Usuario)
                .Include(c => c.Usuario)
                .AsNoTracking();

            if (User.IsInRole("Administrador"))
            {
                // No se aplica ningún filtro.
            }
            else
            {
                int? idUsuario = ObtenerIdUsuarioActual();

                if (!idUsuario.HasValue)
                {
                    return Forbid();
                }


                consulta = consulta.Where(c =>
                    c.HorarioAtencion.IdUsuario == idUsuario.Value);
            }

            var citas = await consulta
                .OrderBy(c => c.FechaHoraProgramada)
                .ToListAsync();


            return View(citas);
        }


        [HttpGet]
        public async Task<IActionResult> Detalle(int id)
        {
            var consulta = _appDbContext.Citas

                .Include(c => c.TipoCita)

                .Include(c => c.HorarioAtencion)
                    .ThenInclude(h => h.Usuario)

                .Include(c => c.Usuario)

                .Include(c => c.HistorialCitas)
                    .ThenInclude(h => h.Usuario)

                .Include(c => c.HistorialCitas)
                    .ThenInclude(h => h.HorarioAnterior)

                .Include(c => c.HistorialCitas)
                    .ThenInclude(h => h.HorarioNuevo)

                .AsNoTracking();


            if (!User.IsInRole("Administrador"))
            {
                int? idUsuario = ObtenerIdUsuarioActual();

                if (!idUsuario.HasValue)
                {
                    return Forbid();
                }


                consulta = consulta.Where(c =>
                    c.HorarioAtencion.IdUsuario == idUsuario.Value);
            }

            Cita? cita = await consulta
                .FirstOrDefaultAsync(c => c.IdCita == id);

            if (cita == null)
            {
                return NotFound();
            }

            cita.HistorialCitas = cita.HistorialCitas
                .OrderBy(h => h.FechaCambio)
                .ToList();


            return View(cita);
        }

        [HttpGet]
        public async Task<IActionResult> Reprogramar(int id)
        {
            var consulta = _appDbContext.Citas
                .Include(c => c.TipoCita)
                .Include(c => c.HorarioAtencion)
                .AsQueryable();

            if (!User.IsInRole("Administrador"))
            {
                int? idUsuario = ObtenerIdUsuarioActual();

                if (!idUsuario.HasValue)
                {
                    return Forbid();
                }

                consulta = consulta.Where(c =>
                    c.HorarioAtencion.IdUsuario == idUsuario.Value);
            }


            Cita? cita = await consulta
                .FirstOrDefaultAsync(c => c.IdCita == id);


            if (cita == null)
            {
                return NotFound();
            }

            if (cita.Estado != "Confirmada")
            {
                TempData["Error"] =
                    "Solo se pueden reprogramar citas confirmadas.";

                return RedirectToAction(nameof(Index));
            }

            if (cita.FechaHoraProgramada <= DateTime.Now)
            {
                TempData["Error"] =
                    "No se puede reprogramar una cita cuya fecha y hora ya llegaron.";

                return RedirectToAction(nameof(Index));
            }

            ReprogramarCitaVM citaVM = new ReprogramarCitaVM
            {
                IdCita = cita.IdCita,

                FechaPreferida = cita.FechaHoraProgramada.Date,

                Modalidad = cita.Modalidad
            };


            CargarModalidades(citaVM, cita.TipoCita);


            return View(citaVM);

        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reprogramar(
            ReprogramarCitaVM citaVM)
        {
            int? idUsuarioActual = ObtenerIdUsuarioActual();

            if (!idUsuarioActual.HasValue)
            {
                return Forbid();
            }

            var consultaModalidades = _appDbContext.Citas
                .Include(c => c.TipoCita)
                .Include(c => c.HorarioAtencion)
                .AsNoTracking()
                .AsQueryable();

            if (!User.IsInRole("Administrador"))
            {
                consultaModalidades = consultaModalidades.Where(c =>
                    c.HorarioAtencion.IdUsuario ==
                    idUsuarioActual.Value);
            }

            Cita? citaParaModalidades = await consultaModalidades
                .FirstOrDefaultAsync(c =>
                    c.IdCita == citaVM.IdCita);


            if (citaParaModalidades == null)
            {
                return NotFound();
            }

            CargarModalidades(
                citaVM,
                citaParaModalidades.TipoCita
            );


            if (!ModelState.IsValid)
            {
                return View(citaVM);
            }


            if (!citaVM.FechaPreferida.HasValue)
            {
                ModelState.AddModelError(
                    "FechaPreferida",
                    "Debe seleccionar una fecha para reprogramar la cita."
                );

                return View(citaVM);
            }

            DateTime fechaSeleccionada =
                citaVM.FechaPreferida.Value.Date;

            if (fechaSeleccionada < DateTime.Today)
            {
                ModelState.AddModelError(
                    "FechaPreferida",
                    "La nueva fecha no puede ser anterior a la fecha actual."
                );

                return View(citaVM);
            }

            await using var transaccion =
                await _appDbContext.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable
                );

            try
            {
                var consulta = _appDbContext.Citas
                    .Include(c => c.TipoCita)
                    .Include(c => c.HorarioAtencion)
                    .AsQueryable();

                if (!User.IsInRole("Administrador"))
                {
                    consulta = consulta.Where(c =>
                        c.HorarioAtencion.IdUsuario ==
                        idUsuarioActual.Value);
                }

                Cita? cita = await consulta
                    .FirstOrDefaultAsync(c =>
                        c.IdCita == citaVM.IdCita);


                if (cita == null)
                {
                    await transaccion.RollbackAsync();

                    return NotFound();
                }


                if (cita.Estado != "Confirmada" ||
                    cita.FechaHoraProgramada <= DateTime.Now)
                {
                    await transaccion.RollbackAsync();

                    TempData["Error"] =
                        "La cita ya no se encuentra disponible para reprogramación.";

                    return RedirectToAction(nameof(Index));
                }

                bool modalidadPermitida =
                    (citaVM.Modalidad == "Presencial" &&
                     cita.TipoCita.PermitePresencial) ||

                    (citaVM.Modalidad == "Virtual" &&
                     cita.TipoCita.PermiteVirtual);


                if (!modalidadPermitida)
                {
                    await transaccion.RollbackAsync();

                    ModelState.AddModelError(
                        "Modalidad",
                        "El tipo de cita seleccionado no permite esta modalidad."
                    );

                    return View(citaVM);
                }


                var disponibilidad =
                    await _citaDisponibilidadService.BuscarHorarioDisponibleAsync(
                        fechaSeleccionada,
                        citaVM.Modalidad,
                        cita.DuracionMinutos,
                        cita.IdCita
                    );

                if (disponibilidad.Horario == null ||
                    !disponibilidad.FechaHora.HasValue)
                {
                    await transaccion.RollbackAsync();

                    ModelState.AddModelError(
                        "FechaPreferida",
                        "No existen horarios disponibles para la fecha y modalidad seleccionadas."
                    );

                    return View(citaVM);
                }


                if (cita.FechaHoraProgramada ==
                        disponibilidad.FechaHora.Value &&
                    cita.Modalidad == citaVM.Modalidad &&
                    cita.IdHorario ==
                        disponibilidad.Horario.IdHorario)
                {
                    await transaccion.RollbackAsync();

                    ModelState.AddModelError(
                        "FechaPreferida",
                        "La cita ya se encuentra programada en ese horario."
                    );

                    return View(citaVM);
                }


                HistorialCita historial = new HistorialCita
                {
                    IdCita = cita.IdCita,

                    EstadoAnterior = cita.Estado,
                    EstadoNuevo = cita.Estado,

                    FechaHoraAnterior = cita.FechaHoraProgramada,
                    FechaHoraNueva = disponibilidad.FechaHora.Value,

                    ModalidadAnterior = cita.Modalidad,
                    ModalidadNueva = citaVM.Modalidad,

                    DuracionAnterior = cita.DuracionMinutos,
                    DuracionNueva = cita.DuracionMinutos,

                    IdHorarioAnterior = cita.IdHorario,
                    IdHorarioNuevo = disponibilidad.Horario.IdHorario,

                    FechaCambio = DateTime.Now,

                    Observacion = string.IsNullOrWhiteSpace(
                        citaVM.Observacion)
                        ? "Cita reprogramada desde el sistema"
                        : citaVM.Observacion.Trim(),

                    OrigenCambio = User.IsInRole("Administrador")
                        ? "Administrador"
                        : "Personal",

                    IdUsuario = idUsuarioActual.Value
                };


                cita.IdHorario = disponibilidad.Horario.IdHorario;

                cita.FechaHoraProgramada =
                    disponibilidad.FechaHora.Value;

                cita.Modalidad = citaVM.Modalidad;


                cita.EnlaceVirtual = null;


                _appDbContext.HistorialCitas.Add(historial);


                await _appDbContext.SaveChangesAsync();


                await transaccion.CommitAsync();


                TempData["Mensaje"] =
                    "La cita fue reprogramada correctamente. " +
                    "Nueva fecha: " +
                    disponibilidad.FechaHora.Value.ToString(
                        "dd/MM/yyyy HH:mm"
                    );


                return RedirectToAction(
                    nameof(Detalle),
                    new { id = cita.IdCita }
                );
            }
            catch (DbUpdateException)
            {
                await transaccion.RollbackAsync();

                ModelState.AddModelError(
                    string.Empty,
                    "No fue posible reprogramar la cita. Por favor, inténtelo nuevamente."
                );

                return View(citaVM);
            }
        }


        private void CargarModalidades(
            ReprogramarCitaVM citaVM,
            TipoCita tipoCita)
        {
            citaVM.Modalidades = new List<SelectListItem>();


            if (tipoCita.PermitePresencial)
            {
                citaVM.Modalidades.Add(new SelectListItem
                {
                    Value = "Presencial",
                    Text = "Presencial"
                });
            }

            if (tipoCita.PermiteVirtual)
            {
                citaVM.Modalidades.Add(new SelectListItem
                {
                    Value = "Virtual",
                    Text = "Virtual"
                });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancelar(int id)
        {
            var consulta = _appDbContext.Citas
                .Include(c => c.HorarioAtencion)
                .AsQueryable();

            if (!User.IsInRole("Administrador"))
            {
                int? idUsuario = ObtenerIdUsuarioActual();

                if (!idUsuario.HasValue)
                {
                    return Forbid();
                }

                consulta = consulta.Where(c =>
                    c.HorarioAtencion.IdUsuario == idUsuario.Value);
            }

            Cita? cita = await consulta
                .FirstOrDefaultAsync(c => c.IdCita == id);


            if (cita == null)
            {
                return NotFound();
            }


            if (cita.Estado != "Confirmada")
            {
                TempData["Error"] =
                    "Solamente se pueden cancelar citas confirmadas.";

                return RedirectToAction(nameof(Detalle), new { id });
            }

            if (cita.FechaHoraProgramada <= DateTime.Now)
            {
                TempData["Error"] =
                    "No se puede cancelar una cita cuya fecha y hora ya llegaron.";

                return RedirectToAction(nameof(Detalle), new { id });
            }

            int? idUsuarioActual = ObtenerIdUsuarioActual();

            if (!idUsuarioActual.HasValue)
            {
                return Forbid();
            }


            HistorialCita historial = new HistorialCita
            {
                IdCita = cita.IdCita,

                EstadoAnterior = cita.Estado,
                EstadoNuevo = "Cancelada",

                FechaHoraAnterior = cita.FechaHoraProgramada,

                ModalidadAnterior = cita.Modalidad,

                DuracionAnterior = cita.DuracionMinutos,

                IdHorarioAnterior = cita.IdHorario,

                FechaCambio = DateTime.Now,

                Observacion = "Cita cancelada desde el panel administrativo.",

                OrigenCambio = User.IsInRole("Administrador")
                    ? "Administrador"
                    : "Personal",

                IdUsuario = idUsuarioActual.Value
            };

            cita.Estado = "Cancelada";

            _appDbContext.HistorialCitas.Add(historial);


            await _appDbContext.SaveChangesAsync();


            TempData["Mensaje"] =
                "La cita fue cancelada correctamente. Su horario quedó disponible.";

            return RedirectToAction(nameof(Detalle), new { id });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador,Personal Administrativo")]
        public async Task<IActionResult> MarcarAtendida(int id)
        {
            // Buscar la cita.
            var consulta = _appDbContext.Citas
                .Include(c => c.HorarioAtencion)
                .AsQueryable();

            if (!User.IsInRole("Administrador"))
            {
                int? idUsuario = ObtenerIdUsuarioActual();

                if (!idUsuario.HasValue)
                {
                    return Forbid();
                }

                consulta = consulta.Where(c =>
                    c.HorarioAtencion.IdUsuario == idUsuario.Value);
            }


            Cita? cita = await consulta
                .FirstOrDefaultAsync(c => c.IdCita == id);


            if (cita == null)
            {
                return NotFound();
            }

            if (cita.Estado != "Confirmada")
            {
                TempData["Error"] =
                    "Solamente se pueden marcar como atendidas las citas confirmadas.";

                return RedirectToAction(nameof(Detalle), new { id });
            }

            if (cita.FechaHoraFinProgramada > DateTime.Now)
            {
                TempData["Error"] =
                    "La cita todavía no ha finalizado su horario programado.";

                return RedirectToAction(nameof(Detalle), new { id });
            }

            int? idUsuarioActual = ObtenerIdUsuarioActual();

            if (!idUsuarioActual.HasValue)
            {
                return Forbid();
            }

            HistorialCita historial = new HistorialCita
            {
                IdCita = cita.IdCita,

                EstadoAnterior = cita.Estado,
                EstadoNuevo = "Atendida",

                FechaCambio = DateTime.Now,

                Observacion =
                    "La atención académica fue realizada correctamente.",

                OrigenCambio = User.IsInRole("Administrador")
                    ? "Administrador"
                    : "Personal",

                IdUsuario = idUsuarioActual.Value
            };


            cita.Estado = "Atendida";


            _appDbContext.HistorialCitas.Add(historial);


            await _appDbContext.SaveChangesAsync();


            TempData["Mensaje"] =
                "La cita fue marcada como atendida correctamente.";


            return RedirectToAction(nameof(Detalle), new { id });
        }


        [HttpGet]
        [Authorize(Roles = "Administrador,Personal Administrativo")]
        public async Task<IActionResult> GestionarEnlace(int id)
        {
            var consulta = _appDbContext.Citas
                .Include(c => c.HorarioAtencion)
                .AsQueryable();

            if (!User.IsInRole("Administrador"))
            {
                int? idUsuario = ObtenerIdUsuarioActual();

                if (!idUsuario.HasValue)
                {
                    return Forbid();
                }

                consulta = consulta.Where(c =>
                    c.HorarioAtencion.IdUsuario == idUsuario.Value);
            }


            Cita? cita = await consulta
                .FirstOrDefaultAsync(c => c.IdCita == id);


            if (cita == null)
            {
                return NotFound();
            }


            if (cita.Modalidad != "Virtual")
            {
                TempData["Error"] =
                    "Solamente se pueden registrar enlaces en citas virtuales.";

                return RedirectToAction(nameof(Detalle), new { id });
            }


            if (cita.Estado != "Confirmada")
            {
                TempData["Error"] =
                    "Solamente se pueden gestionar enlaces de citas confirmadas.";

                return RedirectToAction(nameof(Detalle), new { id });
            }

            EnlaceVirtualCitaVM citaVM = new EnlaceVirtualCitaVM
            {
                IdCita = cita.IdCita,
                EnlaceVirtual = cita.EnlaceVirtual ?? string.Empty
            };


            return View(citaVM);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador,Personal Administrativo")]
        public async Task<IActionResult> GestionarEnlace(
            EnlaceVirtualCitaVM citaVM)
        {
            var consulta = _appDbContext.Citas
                .Include(c => c.HorarioAtencion)
                .AsQueryable();

            if (!User.IsInRole("Administrador"))
            {
                int? idUsuario = ObtenerIdUsuarioActual();

                if (!idUsuario.HasValue)
                {
                    return Forbid();
                }

                consulta = consulta.Where(c =>
                    c.HorarioAtencion.IdUsuario == idUsuario.Value);
            }


            Cita? cita = await consulta
                .FirstOrDefaultAsync(c => c.IdCita == citaVM.IdCita);


            if (cita == null)
            {
                return NotFound();
            }


            if (cita.Modalidad != "Virtual")
            {
                TempData["Error"] =
                    "La cita seleccionada no corresponde a una atención virtual.";

                return RedirectToAction(nameof(Detalle),
                    new { id = cita.IdCita });
            }


            if (cita.Estado != "Confirmada")
            {
                TempData["Error"] =
                    "No se puede modificar el enlace de una cita que no está confirmada.";

                return RedirectToAction(nameof(Detalle),
                    new { id = cita.IdCita });
            }


            if (!ModelState.IsValid)
            {
                return View(citaVM);
            }

            string enlace = citaVM.EnlaceVirtual.Trim();


            bool enlaceValido =
                Uri.TryCreate(enlace, UriKind.Absolute, out Uri? uri) &&
                (uri.Scheme == Uri.UriSchemeHttps ||
                 uri.Scheme == Uri.UriSchemeHttp);


            if (!enlaceValido)
            {
                ModelState.AddModelError(
                    "EnlaceVirtual",
                    "Ingrese un enlace válido que comience con https:// o http://."
                );

                return View(citaVM);
            }

            if (string.Equals(
                cita.EnlaceVirtual,
                enlace,
                StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(
                    "EnlaceVirtual",
                    "El enlace ingresado es igual al que ya está registrado."
                );

                return View(citaVM);
            }

            int? idUsuarioActual = ObtenerIdUsuarioActual();

            if (!idUsuarioActual.HasValue)
            {
                return Forbid();
            }

            bool yaExistiaEnlace =
                !string.IsNullOrWhiteSpace(cita.EnlaceVirtual);


            HistorialCita historial = new HistorialCita
            {
                IdCita = cita.IdCita,

                EstadoAnterior = cita.Estado,
                EstadoNuevo = cita.Estado,

                FechaCambio = DateTime.Now,

                Observacion = yaExistiaEnlace
                    ? "Se actualizó el enlace de atención virtual."
                    : "Se registró el enlace de atención virtual.",

                OrigenCambio = User.IsInRole("Administrador")
                    ? "Administrador"
                    : "Personal",

                IdUsuario = idUsuarioActual.Value
            };

            cita.EnlaceVirtual = enlace;

            _appDbContext.HistorialCitas.Add(historial);


            await _appDbContext.SaveChangesAsync();


            TempData["Mensaje"] = yaExistiaEnlace
                ? "El enlace virtual se actualizó correctamente."
                : "El enlace virtual se registró correctamente.";


            return RedirectToAction(
                nameof(Detalle),
                new { id = cita.IdCita }
            );
        }

    }
}
