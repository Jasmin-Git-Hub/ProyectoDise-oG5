using System.ComponentModel.DataAnnotations;
using ProyectoLuisRebazaNeira.Models;

namespace ProyectoLuisRebazaNeira.ViewModels
{
    public class SeguimientoVM
    {
        [Required(ErrorMessage = "Ingrese su código de seguimiento.")]
        [StringLength(30)]
        [Display(Name = "Código de seguimiento")]
        public string CodigoSeguimiento { get; set; } = string.Empty;


        [Required(ErrorMessage = "Ingrese su correo electrónico.")]
        [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido.")]
        [StringLength(150)]
        [Display(Name = "Correo electrónico")]
        public string CorreoContacto { get; set; } = string.Empty;

        public Consulta? Consulta { get; set; }

        public Cita? Cita { get; set; }

        public bool BusquedaRealizada { get; set; }

        public string? Mensaje { get; set; }
    }
}