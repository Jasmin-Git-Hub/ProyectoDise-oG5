
using ProyectoLuisRebazaNeira.Data;
using ProyectoLuisRebazaNeira.Models;
using ProyectoLuisRebazaNeira.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ProyectoLuisRebazaNeira.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class UsuarioController : Controller
    {
        private readonly AppDbContext _appDbContext;
        private readonly IPasswordHasher<Usuario> _passwordHasher;

        public UsuarioController(
            AppDbContext appDbContext,
            IPasswordHasher<Usuario> passwordHasher)
        {
            _appDbContext = appDbContext;
            _passwordHasher = passwordHasher;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var usuarios = await _appDbContext.Usuarios
                .Include(u => u.Rol)
                .Include(u => u.Carrera)
                .AsNoTracking()
                .OrderBy(u => u.Apellidos)
                .ThenBy(u => u.Nombres)
                .ToListAsync();

            return View(usuarios);
        }

        private async Task CargarListas(
            int? idRolSeleccionado = null,
            int? idCarreraSeleccionada = null,
            int? idCarreraActual = null)
        {
            var roles = await _appDbContext.Roles
                .AsNoTracking()
                .OrderBy(r => r.NombreRol)
                .ToListAsync();

            var carreras = await _appDbContext.Carreras
                .AsNoTracking()
                .Where(c =>
                    c.Activa ||
                    (idCarreraActual.HasValue &&
                     c.IdCarrera == idCarreraActual.Value))
                .OrderBy(c => c.NombreCarrera)
                .ToListAsync();

            ViewBag.Roles = new SelectList(
                roles,
                "IdRol",
                "NombreRol",
                idRolSeleccionado
            );

            ViewBag.Carreras = new SelectList(
                carreras,
                "IdCarrera",
                "NombreCarrera",
                idCarreraSeleccionada
            );
        }


        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            await CargarListas();

            return View();
        }


        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            Usuario? usuario = await _appDbContext.Usuarios
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.IdUsuario == id);

            if (usuario == null)
            {
                return NotFound();
            }

            UsuarioEditarVM usuarioVM = new UsuarioEditarVM
            {
                IdUsuario = usuario.IdUsuario,
                Nombres = usuario.Nombres,
                Apellidos = usuario.Apellidos,
                Correo = usuario.Correo,
                Telefono = usuario.Telefono,
                IdRol = usuario.IdRol,
                IdCarrera = usuario.IdCarrera
            };

            await CargarListas(
                usuarioVM.IdRol,
                usuarioVM.IdCarrera,
                usuario.IdCarrera
            );

            return View(usuarioVM);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(UsuarioEditarVM usuarioVM)
        {
            Usuario? usuario = await _appDbContext.Usuarios
                .FirstOrDefaultAsync(u =>
                    u.IdUsuario == usuarioVM.IdUsuario);

            if (usuario == null)
            {
                return NotFound();
            }

            await CargarListas(
                usuarioVM.IdRol,
                usuarioVM.IdCarrera,
                usuario.IdCarrera
            );

            if (!ModelState.IsValid)
            {
                return View(usuarioVM);
            }

            string correo = usuarioVM.Correo.Trim();

            bool correoExiste = await _appDbContext.Usuarios
                .AnyAsync(u =>
                    u.Correo == correo &&
                    u.IdUsuario != usuarioVM.IdUsuario);

            if (correoExiste)
            {
                ModelState.AddModelError(
                    "Correo",
                    "Este correo ya pertenece a otro usuario."
                );

                return View(usuarioVM);
            }

            bool rolExiste = await _appDbContext.Roles
                .AnyAsync(r => r.IdRol == usuarioVM.IdRol);

            if (!rolExiste)
            {
                ModelState.AddModelError(
                    "IdRol",
                    "El rol seleccionado no es válido."
                );

                return View(usuarioVM);
            }

            if (usuarioVM.IdCarrera.HasValue)
            {
                bool carreraValida = await _appDbContext.Carreras
                    .AnyAsync(c =>
                        c.IdCarrera == usuarioVM.IdCarrera.Value &&
                        (c.Activa || c.IdCarrera == usuario.IdCarrera));

                if (!carreraValida)
                {
                    ModelState.AddModelError(
                        "IdCarrera",
                        "Seleccione una carrera activa válida."
                    );

                    return View(usuarioVM);
                }
            }

            usuario.Nombres = usuarioVM.Nombres.Trim();
            usuario.Apellidos = usuarioVM.Apellidos.Trim();
            usuario.Correo = correo;

            usuario.Telefono = string.IsNullOrWhiteSpace(usuarioVM.Telefono)
                ? null
                : usuarioVM.Telefono.Trim();

            usuario.IdRol = usuarioVM.IdRol;
            usuario.IdCarrera = usuarioVM.IdCarrera;

            await _appDbContext.SaveChangesAsync();

            TempData["Mensaje"] = "Usuario actualizado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(UsuarioVM usuarioVM)
        {
            await CargarListas();

            if (!ModelState.IsValid)
            {
                return View(usuarioVM);
            }

            string correo = usuarioVM.Correo.Trim();

            bool correoExiste = await _appDbContext.Usuarios
                .AnyAsync(u => u.Correo == correo);

            if (correoExiste)
            {
                ModelState.AddModelError(
                    "Correo",
                    "Este correo ya se encuentra registrado."
                );

                return View(usuarioVM);
            }


            bool rolExiste = await _appDbContext.Roles
                .AnyAsync(r => r.IdRol == usuarioVM.IdRol);

            if (!rolExiste)
            {
                ModelState.AddModelError(
                    "IdRol",
                    "El rol seleccionado no es válido."
                );

                return View(usuarioVM);
            }

            if (usuarioVM.IdCarrera.HasValue)
            {
                bool carreraActiva = await _appDbContext.Carreras
                    .AnyAsync(c =>
                        c.IdCarrera == usuarioVM.IdCarrera.Value &&
                        c.Activa);

                if (!carreraActiva)
                {
                    ModelState.AddModelError(
                        "IdCarrera",
                        "Seleccione una carrera activa válida."
                    );

                    return View(usuarioVM);
                }
            }

            Usuario usuario = new Usuario
            {
                Nombres = usuarioVM.Nombres.Trim(),
                Apellidos = usuarioVM.Apellidos.Trim(),
                Correo = correo,
                PasswordHash = string.Empty,

                Telefono = string.IsNullOrWhiteSpace(usuarioVM.Telefono)
                    ? null
                    : usuarioVM.Telefono.Trim(),

                Activo = true,
                FechaCreacion = DateTime.Now,
                IdRol = usuarioVM.IdRol,
                IdCarrera = usuarioVM.IdCarrera
            };

            usuario.PasswordHash = _passwordHasher.HashPassword(
                usuario,
                usuarioVM.Password
            );

            _appDbContext.Usuarios.Add(usuario);

            await _appDbContext.SaveChangesAsync();

            TempData["Mensaje"] = "Usuario registrado correctamente.";

            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            Usuario? usuario = await _appDbContext.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.IdUsuario == id);

            if (usuario == null)
            {
                return NotFound();
            }

            string? idUsuarioActual = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier
            )?.Value;

            if (idUsuarioActual == usuario.IdUsuario.ToString())
            {
                TempData["Error"] =
                    "No puedes cambiar el estado de tu propia cuenta.";

                return RedirectToAction(nameof(Index));
            }

            if (usuario.Activo &&
                usuario.Rol.NombreRol == "Administrador")
            {
                int administradoresActivos =
                    await _appDbContext.Usuarios
                        .Include(u => u.Rol)
                        .CountAsync(u =>
                            u.Activo &&
                            u.Rol.NombreRol == "Administrador");

                if (administradoresActivos <= 1)
                {
                    TempData["Error"] =
                        "No puedes desactivar la última cuenta de administrador.";

                    return RedirectToAction(nameof(Index));
                }
            }

            usuario.Activo = !usuario.Activo;

            await _appDbContext.SaveChangesAsync();

            if (usuario.Activo)
            {
                TempData["Mensaje"] =
                    "La cuenta del usuario ha sido activada correctamente.";
            }
            else
            {
                TempData["Mensaje"] =
                    "La cuenta del usuario ha sido desactivada correctamente.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
