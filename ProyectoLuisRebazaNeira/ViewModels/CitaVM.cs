
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProyectoLuisRebazaNeira.ViewModels
{
    public class CitaVM
    {
        [Range(1, int.MaxValue,
            ErrorMessage = "Seleccione un tipo de cita.")]
        [Display(Name = "Tipo de cita")]
        public int IdTipoCita { get; set; }

        [Required(ErrorMessage = "Seleccione una fecha.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha preferida")]
        public DateTime? FechaPreferida { get; set; }

        [Required(ErrorMessage = "Seleccione una modalidad.")]
        [RegularExpression("^(Presencial|Virtual)$",
            ErrorMessage = "Seleccione una modalidad válida.")]
        [Display(Name = "Modalidad")]
        public string Modalidad { get; set; } = "Presencial";

        [Required(ErrorMessage = "Ingrese sus nombres.")]
        [StringLength(100)]
        [Display(Name = "Nombres y apellidos")]
        public string NombreContacto { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese su correo electrónico.")]
        [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
        [StringLength(150)]
        [Display(Name = "Correo electrónico")]
        public string CorreoContacto { get; set; } = string.Empty;

        [StringLength(20)]
        [Display(Name = "Teléfono")]
        public string? TelefonoContacto { get; set; }

        [Required(ErrorMessage = "Describa el motivo de su cita.")]
        [StringLength(1000,
            ErrorMessage = "El motivo no puede superar los 1000 caracteres.")]
        [Display(Name = "Motivo de la cita")]
        public string Motivo { get; set; } = string.Empty;

        public List<SelectListItem> TiposCita { get; set; }
            = new List<SelectListItem>();
    }
}
