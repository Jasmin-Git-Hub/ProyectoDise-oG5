
using ProyectoLuisRebazaNeira.Data;
using ProyectoLuisRebazaNeira.Models;
using ProyectoLuisRebazaNeira.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ProyectoLuisRebazaNeira.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class HorarioAtencionController : Controller
    {
        private readonly AppDbContext _appDbContext;

        public HorarioAtencionController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }


        private async Task CargarListas(
            HorarioAtencionVM horarioVM,
            int? idUsuarioSeleccionado = null)
        {

            var personal = await _appDbContext.Usuarios
                .Include(u => u.Rol)
                .AsNoTracking()
                .Where(u =>
                    u.Rol.NombreRol == "Personal Administrativo" &&
                    (u.Activo ||
                     (idUsuarioSeleccionado.HasValue &&
                      u.IdUsuario == idUsuarioSeleccionado.Value)))
                .OrderBy(u => u.Apellidos)
                .ThenBy(u => u.Nombres)
                .ToListAsync();

            horarioVM.PersonalAdministrativo = personal
                .Select(u => new SelectListItem
                {
                    Value = u.IdUsuario.ToString(),
                    Text = u.Nombres + " " + u.Apellidos
                })
                .ToList();

            horarioVM.DiasSemana = new List<SelectListItem>
            {
                new SelectListItem { Value = "0", Text = "Domingo" },
                new SelectListItem { Value = "1", Text = "Lunes" },
                new SelectListItem { Value = "2", Text = "Martes" },
                new SelectListItem { Value = "3", Text = "Miércoles" },
                new SelectListItem { Value = "4", Text = "Jueves" },
                new SelectListItem { Value = "5", Text = "Viernes" },
                new SelectListItem { Value = "6", Text = "Sábado" }
            };
        }


        private async Task<bool> ValidarHorarioAsync(
            HorarioAtencionVM horarioVM,
            int? idHorarioExcluir = null)
        {
            if (horarioVM.DiaSemana < 0 ||
                horarioVM.DiaSemana > 6)
            {
                ModelState.AddModelError(
                    "DiaSemana",
                    "El día seleccionado no es válido."
                );

                return false;
            }

            if (!horarioVM.HoraInicio.HasValue ||
                !horarioVM.HoraFin.HasValue)
            {
                ModelState.AddModelError(
                    "HoraInicio",
                    "Debes ingresar la hora de inicio y la hora de fin."
                );

                return false;
            }

            TimeOnly horaInicio = horarioVM.HoraInicio.Value;
            TimeOnly horaFin = horarioVM.HoraFin.Value;

            if (horaInicio >= horaFin)
            {
                ModelState.AddModelError(
                    "HoraFin",
                    "La hora de fin debe ser posterior a la hora de inicio."
                );

                return false;
            }

            if (horarioVM.ModalidadDisponible != "Presencial" &&
                horarioVM.ModalidadDisponible != "Virtual" &&
                horarioVM.ModalidadDisponible != "Ambas")
            {
                ModelState.AddModelError(
                    "ModalidadDisponible",
                    "La modalidad seleccionada no es válida."
                );

                return false;
            }


            Usuario? usuario = await _appDbContext.Usuarios
                .Include(u => u.Rol)
                .AsNoTracking()
                .FirstOrDefaultAsync(u =>
                    u.IdUsuario == horarioVM.IdUsuario &&
                    u.Rol.NombreRol == "Personal Administrativo");


            if (usuario == null)
            {
                ModelState.AddModelError(
                    "IdUsuario",
                    "El usuario seleccionado no pertenece al personal administrativo."
                );

                return false;
            }

            if (!usuario.Activo)
            {
                ModelState.AddModelError(
                    "IdUsuario",
                    "No se pueden asignar horarios a un trabajador inactivo."
                );

                return false;
            }

            if (!horarioVM.Activo)
            {
                return true;
            }

            bool existeCruce = await _appDbContext.HorariosAtencion
                .AnyAsync(h =>
                    h.IdUsuario == horarioVM.IdUsuario &&
                    h.DiaSemana == horarioVM.DiaSemana &&
                    h.Activo &&
                    h.IdHorario != (idHorarioExcluir ?? 0) &&
                    h.HoraInicio < horaFin &&
                    h.HoraFin > horaInicio);


            if (existeCruce)
            {
                ModelState.AddModelError(
                    "HoraInicio",
                    "El trabajador ya tiene un horario activo que se superpone con el horario seleccionado."
                );

                return false;
            }

            return true;
        }


        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var horarios = await _appDbContext.HorariosAtencion
                .Include(h => h.Usuario)
                .AsNoTracking()
                .OrderBy(h => h.DiaSemana)
                .ThenBy(h => h.HoraInicio)
                .ToListAsync();

            return View(horarios);
        }


        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            HorarioAtencionVM horarioVM = new HorarioAtencionVM();

            await CargarListas(horarioVM);

            return View(horarioVM);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(
            HorarioAtencionVM horarioVM)
        {
            await CargarListas(
                horarioVM,
                horarioVM.IdUsuario
            );

            if (!ModelState.IsValid)
            {
                return View(horarioVM);
            }

            bool horarioValido = await ValidarHorarioAsync(horarioVM);

            if (!horarioValido)
            {
                return View(horarioVM);
            }

            HorarioAtencion horario = new HorarioAtencion
            {
                IdUsuario = horarioVM.IdUsuario,

                DiaSemana = horarioVM.DiaSemana,

                HoraInicio = horarioVM.HoraInicio!.Value,

                HoraFin = horarioVM.HoraFin!.Value,

                ModalidadDisponible = horarioVM.ModalidadDisponible,

                Activo = horarioVM.Activo
            };


            _appDbContext.HorariosAtencion.Add(horario);

            await _appDbContext.SaveChangesAsync();


            TempData["Mensaje"] =
                "Horario de atención registrado correctamente.";

            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            HorarioAtencion? horario = await _appDbContext.HorariosAtencion
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.IdHorario == id);


            if (horario == null)
            {
                return NotFound();
            }

            HorarioAtencionVM horarioVM = new HorarioAtencionVM
            {
                IdHorario = horario.IdHorario,

                IdUsuario = horario.IdUsuario,

                DiaSemana = horario.DiaSemana,

                HoraInicio = horario.HoraInicio,

                HoraFin = horario.HoraFin,

                ModalidadDisponible = horario.ModalidadDisponible,

                Activo = horario.Activo
            };

            await CargarListas(
                horarioVM,
                horarioVM.IdUsuario
            );

            return View(horarioVM);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(
            HorarioAtencionVM horarioVM)
        {
            await CargarListas(
                horarioVM,
                horarioVM.IdUsuario
            );

            if (!ModelState.IsValid)
            {
                return View(horarioVM);
            }

            HorarioAtencion? horario =
                await _appDbContext.HorariosAtencion
                    .FirstOrDefaultAsync(h =>
                        h.IdHorario == horarioVM.IdHorario);


            if (horario == null)
            {
                return NotFound();
            }

            bool horarioValido = await ValidarHorarioAsync(
                horarioVM,
                horarioVM.IdHorario
            );


            if (!horarioValido)
            {
                return View(horarioVM);
            }

            TimeOnly horaInicio = horarioVM.HoraInicio!.Value;
            TimeOnly horaFin = horarioVM.HoraFin!.Value;

            bool tieneCitas = await _appDbContext.Citas
                .AnyAsync(c => c.IdHorario == horario.IdHorario);

            bool modificaHorario =
                horario.IdUsuario != horarioVM.IdUsuario ||
                horario.DiaSemana != horarioVM.DiaSemana ||
                horario.HoraInicio != horaInicio ||
                horario.HoraFin != horaFin ||
                horario.ModalidadDisponible != horarioVM.ModalidadDisponible;

            if (tieneCitas && modificaHorario)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Este horario ya tiene citas registradas. Para conservar el historial, no se pueden modificar sus datos principales. Desactiva este horario y registra uno nuevo."
                );

                return View(horarioVM);
            }

            horario.IdUsuario = horarioVM.IdUsuario;

            horario.DiaSemana = horarioVM.DiaSemana;

            horario.HoraInicio = horaInicio;

            horario.HoraFin = horaFin;

            horario.ModalidadDisponible =
                horarioVM.ModalidadDisponible;

            horario.Activo = horarioVM.Activo;

            await _appDbContext.SaveChangesAsync();


            TempData["Mensaje"] =
                "Horario de atención actualizado correctamente.";

            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            HorarioAtencion? horario =
                await _appDbContext.HorariosAtencion
                    .FirstOrDefaultAsync(h => h.IdHorario == id);


            if (horario == null)
            {
                return NotFound();
            }

            if (!horario.Activo)
            {
                Usuario? usuario = await _appDbContext.Usuarios
                    .Include(u => u.Rol)
                    .FirstOrDefaultAsync(u =>
                        u.IdUsuario == horario.IdUsuario &&
                        u.Rol.NombreRol == "Personal Administrativo" &&
                        u.Activo);


                if (usuario == null)
                {
                    TempData["Error"] =
                        "No se puede activar el horario porque el trabajador no está activo.";

                    return RedirectToAction(nameof(Index));
                }

                bool existeCruce =
                    await _appDbContext.HorariosAtencion
                        .AnyAsync(h =>
                            h.IdUsuario == horario.IdUsuario &&
                            h.DiaSemana == horario.DiaSemana &&
                            h.Activo &&
                            h.IdHorario != horario.IdHorario &&
                            h.HoraInicio < horario.HoraFin &&
                            h.HoraFin > horario.HoraInicio);


                if (existeCruce)
                {
                    TempData["Error"] =
                        "No se puede activar el horario porque se superpone con otro horario activo.";

                    return RedirectToAction(nameof(Index));
                }
            }

            horario.Activo = !horario.Activo;

            await _appDbContext.SaveChangesAsync();


            TempData["Mensaje"] = horario.Activo
                ? "Horario activado correctamente."
                : "Horario desactivado correctamente.";


            return RedirectToAction(nameof(Index));
        }
    }
}
