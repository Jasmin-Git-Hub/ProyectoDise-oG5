
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProyectoLuisRebazaNeira.ViewModels
{
    public class ReprogramarCitaVM
    {
        public int IdCita { get; set; }


        [Required(ErrorMessage = "Seleccione una nueva fecha.")]
        [DataType(DataType.Date)]
        [Display(Name = "Nueva fecha preferida")]
        public DateTime? FechaPreferida { get; set; }


        [Required(ErrorMessage = "Seleccione una modalidad.")]
        [RegularExpression("^(Presencial|Virtual)$",
            ErrorMessage = "Seleccione una modalidad válida.")]
        [Display(Name = "Nueva modalidad")]
        public string Modalidad { get; set; } = "Presencial";


        [StringLength(500,
            ErrorMessage = "La observación no puede superar los 500 caracteres.")]
        [Display(Name = "Motivo de la reprogramación")]
        public string? Observacion { get; set; }
        public List<SelectListItem> Modalidades { get; set; }
            = new List<SelectListItem>();
    }
}
