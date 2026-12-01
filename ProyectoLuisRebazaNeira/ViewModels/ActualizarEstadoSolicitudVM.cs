
using System.ComponentModel.DataAnnotations;

namespace ProyectoLuisRebazaNeira.ViewModels
{
    public class ActualizarEstadoSolicitudVM
    {
        public int IdSolicitud { get; set; }

        [Required(ErrorMessage = "Seleccione un estado.")]
        [StringLength(30)]
        [Display(Name = "Nuevo estado")]
        public string EstadoNuevo { get; set; } = string.Empty;

        [StringLength(500,
            ErrorMessage = "La observación no puede superar los 500 caracteres.")]
        [Display(Name = "Observación")]
        public string? Observacion { get; set; }
    }
}
