
using System.ComponentModel.DataAnnotations;

namespace ProyectoLuisRebazaNeira.ViewModels
{
    public class RespuestaConsultaVM
    {
        [Required(ErrorMessage = "La respuesta es obligatoria.")]
        [StringLength(1000,
            ErrorMessage = "La respuesta no puede superar los 1000 caracteres.")]
        public string Contenido { get; set; } = string.Empty;
    }
}
