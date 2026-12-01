
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoLuisRebazaNeira.Data;
using ProyectoLuisRebazaNeira.Models;
using ProyectoLuisRebazaNeira.ViewModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;

namespace ProyectoLuisRebazaNeira.Controllers
{
    [Authorize]
    public class SolicitudesController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<SolicitudesController> _logger;

        private static readonly string[] TiposSolicitud =
        {
            "Constancia de estudios",
            "Certificado de estudios",
            "Récord académico",
            "Reserva de matrícula",
            "Reincorporación académica",
            "Convalidación de cursos",
            "Traslado de carrera",
            "Rectificación de datos",
            "Duplicado de documentos",
            "Otros trámites académicos"
        };
        private static readonly string[] EstadosSolicitud =
        {
            "Registrada",
            "En revisión",
            "Observada",
            "Aprobada",
            "Rechazada",
            "Finalizada"
        };
        private const int MaximoDocumentos = 3;
        private const long TamanoMaximoDocumento = 5 * 1024 * 1024;

        private static readonly HashSet<string> ExtensionesPermitidas =
            new(StringComparer.OrdinalIgnoreCase)
            {
        ".pdf",
        ".jpg",
        ".jpeg",
        ".png",
        ".doc",
        ".docx"
            };

        public SolicitudesController(
            AppDbContext context,
            IWebHostEnvironment environment,
            ILogger<SolicitudesController> logger)
        {
            _context = context;
            _environment = environment;
            _logger = logger;
        }

        private void CargarTiposSolicitud()
        {
            ViewBag.TiposSolicitud = new SelectList(TiposSolicitud);
        }
        private void CargarEstadosSolicitud(string? estadoSeleccionado = null)
        {
            ViewBag.EstadosSolicitud = new SelectList(
                EstadosSolicitud,
                estadoSeleccionado);
        }

        private async Task ValidarDocumentosAsync(List<IFormFile> documentos)
        {
            var archivos = (documentos ?? new List<IFormFile>())
                .Where(d => d != null &&
                            !string.IsNullOrWhiteSpace(d.FileName))
                .ToList();

            if (archivos.Count > MaximoDocumentos)
            {
                ModelState.AddModelError(
                    nameof(SolicitudAcademicaVM.Documentos),
                    $"Solo puede adjuntar un máximo de {MaximoDocumentos} archivos.");
            }

            foreach (var archivo in archivos)
            {
                string nombreArchivo = Path.GetFileName(archivo.FileName);

                if (archivo.Length == 0)
                {
                    ModelState.AddModelError(
                        nameof(SolicitudAcademicaVM.Documentos),
                        $"El archivo {nombreArchivo} está vacío.");
                    continue;
                }

                if (archivo.Length > TamanoMaximoDocumento)
                {
                    ModelState.AddModelError(
                        nameof(SolicitudAcademicaVM.Documentos),
                        $"El archivo {nombreArchivo} supera el límite de 5 MB.");
                    continue;
                }

                string extension = Path.GetExtension(nombreArchivo);

                if (!ExtensionesPermitidas.Contains(extension))
                {
                    ModelState.AddModelError(
                        nameof(SolicitudAcademicaVM.Documentos),
                        $"El formato del archivo {nombreArchivo} no está permitido.");
                    continue;
                }

                if (!await TieneFirmaValidaAsync(archivo))
                {
                    ModelState.AddModelError(
                        nameof(SolicitudAcademicaVM.Documentos),
                        $"El contenido del archivo {nombreArchivo} no coincide con su formato.");
                }
            }
        }

        private static async Task<bool> TieneFirmaValidaAsync(IFormFile archivo)
        {
            byte[] firma = new byte[8];

            using var stream = archivo.OpenReadStream();

            int bytesLeidos = await stream.ReadAsync(
                firma.AsMemory(0, firma.Length));

            string extension = Path.GetExtension(archivo.FileName)
                .ToLowerInvariant();

            return extension switch
            {
                ".pdf" =>
                    bytesLeidos >= 5 &&
                    firma[0] == 0x25 && firma[1] == 0x50 &&
                    firma[2] == 0x44 && firma[3] == 0x46 &&
                    firma[4] == 0x2D,

                ".jpg" or ".jpeg" =>
                    bytesLeidos >= 3 &&
                    firma[0] == 0xFF &&
                    firma[1] == 0xD8 &&
                    firma[2] == 0xFF,

                ".png" =>
                    bytesLeidos >= 8 &&
                    firma.SequenceEqual(new byte[]
                    {
                0x89, 0x50, 0x4E, 0x47,
                0x0D, 0x0A, 0x1A, 0x0A
                    }),

                ".doc" =>
                    bytesLeidos >= 8 &&
                    firma.SequenceEqual(new byte[]
                    {
                0xD0, 0xCF, 0x11, 0xE0,
                0xA1, 0xB1, 0x1A, 0xE1
                    }),

                ".docx" =>
                    bytesLeidos >= 4 &&
                    firma[0] == 0x50 &&
                    firma[1] == 0x4B &&
                    firma[2] == 0x03 &&
                    firma[3] == 0x04,

                _ => false
            };
        }

        [HttpGet]
        [Authorize(Roles = "Estudiante")]
        public IActionResult Crear()
        {
            CargarTiposSolicitud();

            return View(new SolicitudAcademicaVM());
        }

        [HttpPost]
        [Authorize(Roles = "Estudiante")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(
            SolicitudAcademicaVM solicitudVM)
        {
            if (!TiposSolicitud.Contains(solicitudVM.TipoSolicitud))
            {
                ModelState.AddModelError(
                    nameof(solicitudVM.TipoSolicitud),
                    "Seleccione un tipo de solicitud válido.");
            }
            await ValidarDocumentosAsync(solicitudVM.Documentos);
            if (!ModelState.IsValid)
            {
                CargarTiposSolicitud();

                return View(solicitudVM);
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

            DateTime fechaRegistro = DateTime.Now;

            var solicitud = new SolicitudAcademica
            {
                TipoSolicitud = solicitudVM.TipoSolicitud,
                Descripcion = solicitudVM.Descripcion.Trim(),
                FechaRegistro = fechaRegistro,
                Estado = "Registrada",
                IdUsuario = usuario.IdUsuario
            };

            var historial = new HistorialSolicitud
            {
                EstadoAnterior = null,
                EstadoNuevo = "Registrada",
                FechaCambio = fechaRegistro,
                Observacion = "Registro inicial de la solicitud.",
                IdUsuario = usuario.IdUsuario,
                SolicitudAcademica = solicitud
            };


            solicitud.HistorialSolicitudes.Add(historial);

            var archivosFisicosGuardados = new List<string>();

            var documentosAdjuntos = solicitudVM.Documentos?
                .Where(d => d != null &&
                            d.Length > 0 &&
                            !string.IsNullOrWhiteSpace(d.FileName))
                .ToList() ?? new List<IFormFile>();

            await using var transaccion =
                await _context.Database.BeginTransactionAsync();

            try
            {
                _context.SolicitudesAcademicas.Add(solicitud);
                await _context.SaveChangesAsync();

                if (documentosAdjuntos.Count > 0)
                {
                    string carpetaSolicitud = Path.Combine(
                        _environment.ContentRootPath,
                        "AlmacenamientoPrivado",
                        "Solicitudes",
                        solicitud.IdSolicitud.ToString());

                    Directory.CreateDirectory(carpetaSolicitud);

                    foreach (var archivo in documentosAdjuntos)
                    {
                        string nombreOriginal = Path.GetFileName(archivo.FileName);
                        string extension = Path.GetExtension(nombreOriginal)
                            .ToLowerInvariant();

                        if (nombreOriginal.Length > 255)
                        {
                            nombreOriginal = nombreOriginal[..255];
                        }

                        string nombreInterno = $"{Guid.NewGuid():N}{extension}";

                        string rutaFisica = Path.Combine(
                            carpetaSolicitud,
                            nombreInterno);

                        await using (var stream = new FileStream(
                            rutaFisica,
                            FileMode.CreateNew,
                            FileAccess.Write,
                            FileShare.None))
                        {
                            await archivo.CopyToAsync(stream);
                        }

                        archivosFisicosGuardados.Add(rutaFisica);

                        string rutaRelativa = Path.Combine(
                            "Solicitudes",
                            solicitud.IdSolicitud.ToString(),
                            nombreInterno).Replace("\\", "/");

                        var documento = new DocumentoSolicitud
                        {
                            NombreOriginal = nombreOriginal,
                            RutaAlmacenamiento = rutaRelativa,
                            TipoMime = ObtenerTipoMime(extension),
                            TamanoBytes = archivo.Length,
                            FechaSubida = DateTime.Now,
                            IdSolicitud = solicitud.IdSolicitud,
                            IdUsuario = usuario.IdUsuario
                        };

                        _context.DocumentosSolicitudes.Add(documento);
                    }
                }

                await _context.SaveChangesAsync();

                await transaccion.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaccion.RollbackAsync();

                foreach (string ruta in archivosFisicosGuardados)
                {
                    try
                    {
                        if (System.IO.File.Exists(ruta))
                        {
                            System.IO.File.Delete(ruta);
                        }
                    }
                    catch (Exception errorLimpieza)
                    {
                        _logger.LogError(
                            errorLimpieza,
                            "No se pudo eliminar el archivo: {RutaArchivo}",
                            ruta);
                    }
                }

                _logger.LogError(
                    ex,
                    "Ocurrió un error al registrar la solicitud y sus documentos.");

                ModelState.AddModelError(
                    string.Empty,
                    "No fue posible registrar la solicitud. Inténtelo nuevamente.");

                CargarTiposSolicitud();
                return View(solicitudVM);
            }

            TempData["MensajeExito"] =
                "La solicitud académica se registró correctamente.";

            return RedirectToAction(nameof(MisSolicitudes));

        }

        [HttpGet]
        [Authorize(Roles = "Estudiante")]
        public async Task<IActionResult> MisSolicitudes()
        {
            string? idUsuarioClaim =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(idUsuarioClaim, out int idUsuario))
            {
                return Forbid();
            }

            var solicitudes = await _context.SolicitudesAcademicas
                .AsNoTracking()
                .Where(s => s.IdUsuario == idUsuario)
                .OrderByDescending(s => s.FechaRegistro)
                .ToListAsync();

            return View(solicitudes);
        }

        [HttpGet]
        [Authorize(Roles = "Estudiante,Administrador,Personal Administrativo")]
        public async Task<IActionResult> Detalle(int id)
        {
            var solicitud = await _context.SolicitudesAcademicas
                .AsNoTracking()
                .Include(s => s.Usuario)
                .Include(s => s.HistorialSolicitudes)
                    .ThenInclude(h => h.Usuario)
                .Include(s => s.DocumentosSolicitudes)
                    .ThenInclude(d => d.Usuario)
                .FirstOrDefaultAsync(s => s.IdSolicitud == id);

            if (solicitud == null)
            {
                return NotFound();
            }

            if (User.IsInRole("Estudiante"))
            {
                string? idUsuarioClaim =
                    User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (!int.TryParse(idUsuarioClaim, out int idUsuario))
                {
                    return Forbid();
                }

                if (solicitud.IdUsuario != idUsuario)
                {
                    return Forbid();
                }
            }
            else if (!User.IsInRole("Administrador") &&
                     !User.IsInRole("Personal Administrativo"))
            {
                return Forbid();
            }

            return View(solicitud);
        }


        [HttpGet]
        [Authorize(Roles = "Estudiante,Administrador,Personal Administrativo")]
        public async Task<IActionResult> DescargarDocumento(int id)
        {
            var documento = await _context.DocumentosSolicitudes
                .AsNoTracking()
                .Include(d => d.SolicitudAcademica)
                .FirstOrDefaultAsync(d => d.IdDocumento == id);

            if (documento == null)
            {
                return NotFound();
            }

            if (User.IsInRole("Estudiante"))
            {
                string? idUsuarioClaim =
                    User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (!int.TryParse(idUsuarioClaim, out int idUsuario))
                {
                    return Forbid();
                }

                if (documento.SolicitudAcademica.IdUsuario != idUsuario)
                {
                    return Forbid();
                }
            }
            else if (!User.IsInRole("Administrador") &&
                     !User.IsInRole("Personal Administrativo"))
            {
                return Forbid();
            }

            string carpetaPrivada = Path.GetFullPath(
                Path.Combine(
                    _environment.ContentRootPath,
                    "AlmacenamientoPrivado"));

            string rutaRelativa = documento.RutaAlmacenamiento
                .Replace('/', Path.DirectorySeparatorChar);

            string rutaFisica = Path.GetFullPath(
                Path.Combine(carpetaPrivada, rutaRelativa));

            string prefijoPermitido =
                carpetaPrivada.TrimEnd(Path.DirectorySeparatorChar)
                + Path.DirectorySeparatorChar;

            if (!rutaFisica.StartsWith(
                prefijoPermitido,
                StringComparison.OrdinalIgnoreCase))
            {
                return Forbid();
            }

            if (!System.IO.File.Exists(rutaFisica))
            {
                return NotFound();
            }

            return PhysicalFile(
                rutaFisica,
                documento.TipoMime,
                documento.NombreOriginal);
        }


        [HttpGet]
        [Authorize(Roles = "Administrador,Personal Administrativo")]
        public async Task<IActionResult> Index()
        {
            var solicitudes = await _context.SolicitudesAcademicas
                .AsNoTracking()
                .Include(s => s.Usuario)
                .OrderByDescending(s => s.FechaRegistro)
                .ToListAsync();

            return View(solicitudes);
        }
        [HttpGet]
        [Authorize(Roles = "Administrador,Personal Administrativo")]
        public async Task<IActionResult> ActualizarEstado(int id)
        {
            var solicitud = await _context.SolicitudesAcademicas
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.IdSolicitud == id);

            if (solicitud == null)
            {
                return NotFound();
            }

            ViewBag.EstadoActual = solicitud.Estado;

            CargarEstadosSolicitud();

            var solicitudVM = new ActualizarEstadoSolicitudVM
            {
                IdSolicitud = solicitud.IdSolicitud
            };

            return View(solicitudVM);
        }
        [HttpPost]
        [Authorize(Roles = "Administrador,Personal Administrativo")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActualizarEstado(
            ActualizarEstadoSolicitudVM solicitudVM)
        {
            if (!EstadosSolicitud.Contains(solicitudVM.EstadoNuevo))
            {
                ModelState.AddModelError(
                    nameof(solicitudVM.EstadoNuevo),
                    "Seleccione un estado válido.");
            }

            var solicitud = await _context.SolicitudesAcademicas
                .FirstOrDefaultAsync(s =>
                    s.IdSolicitud == solicitudVM.IdSolicitud);

            if (solicitud == null)
            {
                return NotFound();
            }

            ViewBag.EstadoActual = solicitud.Estado;

            if (string.Equals(
                solicitud.Estado,
                solicitudVM.EstadoNuevo,
                StringComparison.Ordinal))
            {
                ModelState.AddModelError(
                    nameof(solicitudVM.EstadoNuevo),
                    "Seleccione un estado diferente al actual.");
            }

            if (!ModelState.IsValid)
            {
                CargarEstadosSolicitud(solicitudVM.EstadoNuevo);
                return View(solicitudVM);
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

            string estadoAnterior = solicitud.Estado;

            solicitud.Estado = solicitudVM.EstadoNuevo;

            var historial = new HistorialSolicitud
            {
                EstadoAnterior = estadoAnterior,
                EstadoNuevo = solicitudVM.EstadoNuevo,
                FechaCambio = DateTime.Now,
                Observacion = string.IsNullOrWhiteSpace(
                    solicitudVM.Observacion)
                        ? null
                        : solicitudVM.Observacion.Trim(),
                IdSolicitud = solicitud.IdSolicitud,
                IdUsuario = usuario.IdUsuario
            };

            _context.HistorialSolicitudes.Add(historial);

            await _context.SaveChangesAsync();

            TempData["MensajeExito"] =
                "El estado de la solicitud se actualizó correctamente.";

            return RedirectToAction(
                nameof(Detalle),
                new { id = solicitud.IdSolicitud });
        }
        private static string ObtenerTipoMime(string extension)
        {
            return extension.ToLowerInvariant() switch
            {
                ".pdf" => "application/pdf",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".doc" => "application/msword",
                ".docx" =>
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                _ => "application/octet-stream"
            };
        }
    }
}
