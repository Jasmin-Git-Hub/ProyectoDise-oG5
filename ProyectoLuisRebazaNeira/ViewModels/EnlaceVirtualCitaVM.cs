
using System.ComponentModel.DataAnnotations;

namespace ProyectoLuisRebazaNeira.ViewModels
{
    public class EnlaceVirtualCitaVM
    {
        public int IdCita { get; set; }

        [Required(ErrorMessage = "El enlace de atención es obligatorio.")]
        [Url(ErrorMessage = "Ingrese una dirección URL válida.")]
        [StringLength(500,
            ErrorMessage = "El enlace no puede superar los 500 caracteres.")]
        [Display(Name = "Enlace de atención virtual")]
        public string EnlaceVirtual { get; set; } = string.Empty;
    }
}
