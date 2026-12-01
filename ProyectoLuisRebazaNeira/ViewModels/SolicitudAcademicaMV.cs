
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace ProyectoLuisRebazaNeira.ViewModels
{
    public class SolicitudAcademicaVM
    {
        [Required(ErrorMessage = "Seleccione un tipo de solicitud.")]
        [StringLength(100)]
        [Display(Name = "Tipo de solicitud")]
        public string TipoSolicitud { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(1000,
            ErrorMessage = "La descripción no puede superar los 1000 caracteres.")]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; } = string.Empty;

        [Display(Name = "Documentos adjuntos")]
        public List<IFormFile> Documentos { get; set; } = new List<IFormFile>();
    }
}
