
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProyectoLuisRebazaNeira.ViewModels
{
    public class HorarioAtencionVM : IValidatableObject
    {
        public int IdHorario { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Seleccione al personal administrativo.")]
        [Display(Name = "Personal administrativo")]
        public int IdUsuario { get; set; }

        [Range(0, 6,
            ErrorMessage = "Seleccione un día válido.")]
        [Display(Name = "Día de atención")]
        public int DiaSemana { get; set; } = -1;

        [Required(ErrorMessage = "Seleccione la hora de inicio.")]
        [DataType(DataType.Time)]
        [Display(Name = "Hora de inicio")]
        public TimeOnly? HoraInicio { get; set; }

        [Required(ErrorMessage = "Seleccione la hora de finalización.")]
        [DataType(DataType.Time)]
        [Display(Name = "Hora de finalización")]
        public TimeOnly? HoraFin { get; set; }

        [Required(ErrorMessage = "Seleccione una modalidad.")]
        [RegularExpression("^(Presencial|Virtual|Ambas)$",
            ErrorMessage = "Seleccione una modalidad válida.")]
        [StringLength(20)]
        [Display(Name = "Modalidad disponible")]
        public string ModalidadDisponible { get; set; } = "Ambas";

        public bool Activo { get; set; } = true;
        public List<SelectListItem> PersonalAdministrativo { get; set; }
            = new List<SelectListItem>();

        public List<SelectListItem> DiasSemana { get; set; }
            = new List<SelectListItem>();

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (HoraInicio.HasValue &&
                HoraFin.HasValue &&
                HoraInicio.Value >= HoraFin.Value)
            {
                yield return new ValidationResult(
                    "La hora de inicio debe ser anterior a la hora de finalización.",
                    new[]
                    {
                        nameof(HoraInicio),
                        nameof(HoraFin)
                    }
                );
            }
        }
    }
}
