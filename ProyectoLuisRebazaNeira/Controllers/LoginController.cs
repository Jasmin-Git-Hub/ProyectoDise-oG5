
using ProyectoLuisRebazaNeira.Data;
using ProyectoLuisRebazaNeira.Models;
using ProyectoLuisRebazaNeira.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ProyectoLuisRebazaNeira.Controllers
{
    public class LoginController : Controller
    {
        private readonly AppDbContext _appDbContext;

        private readonly IPasswordHasher<Usuario> _passwordHasher;

        public LoginController(
            AppDbContext appDbContext,
            IPasswordHasher<Usuario> passwordHasher)
        {
            _appDbContext = appDbContext;
            _passwordHasher = passwordHasher;
        }

        private IActionResult RedirigirSegunRol(string? rol)
        {
            switch (rol)
            {
                case "Administrador":
                    return RedirectToAction("Index", "Panel");

                case "Personal Administrativo":
                    return RedirectToAction("Personal", "Panel");

                case "Estudiante":
                    return RedirectToAction("Estudiante", "Panel");

                case "Postulante":
                    return RedirectToAction("Postulante", "Panel");

                default:
                    return RedirectToAction(nameof(AccesoDenegado));
            }
        }


        [HttpGet]
        public IActionResult Login()
        {

            if (User.Identity?.IsAuthenticated == true)
            {
                string? rol = User.FindFirstValue(ClaimTypes.Role);

                return RedirigirSegunRol(rol);
            }

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM loginVM)
        {
            if (!ModelState.IsValid)
            {
                return View(loginVM);
            }

            Usuario? usuario = await _appDbContext.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u =>
                    u.Correo == loginVM.Correo && u.Activo);

            if (usuario == null)
            {
                ViewData["Mensaje"] =
                    "Correo o contraseña incorrectos.";

                return View(loginVM);
            }

            var resultado = _passwordHasher.VerifyHashedPassword(
                usuario,
                usuario.PasswordHash,
                loginVM.Password
            );

            if (resultado == PasswordVerificationResult.Failed)
            {
                ViewData["Mensaje"] =
                    "Correo o contraseña incorrectos.";

                return View(loginVM);
            }


            string nombreCompleto =
                usuario.Nombres + " " + usuario.Apellidos;

            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    usuario.IdUsuario.ToString()
                ),

                new Claim(
                    ClaimTypes.Name,
                    nombreCompleto
                ),

                new Claim(
                    ClaimTypes.Email,
                    usuario.Correo
                ),

                new Claim(
                    ClaimTypes.Role,
                    usuario.Rol.NombreRol
                )
            };

            var identidad = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identidad);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );


            HttpContext.Session.SetInt32(
                "IdUsuario",
                usuario.IdUsuario
            );

            HttpContext.Session.SetString(
                "NombreUsuario",
                nombreCompleto
            );

            HttpContext.Session.SetString(
                "CorreoUsuario",
                usuario.Correo
            );

            HttpContext.Session.SetString(
                "RolUsuario",
                usuario.Rol.NombreRol
            );

            return RedirigirSegunRol(usuario.Rol.NombreRol);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            HttpContext.Session.Clear();

            return RedirectToAction("Login", "Login");
        }


        [HttpGet]
        public IActionResult AccesoDenegado()
        {
            return View();
        }
    }
}
