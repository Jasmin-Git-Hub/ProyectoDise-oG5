
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoLuisRebazaNeira.Models
{
    public class TipoCita : IValidatableObject
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdTipoCita { get; set; }

        [Required(ErrorMessage = "El nombre del tipo de cita es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
        [Display(Name = "Nombre del tipo de cita")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        [Range(1, 1440, ErrorMessage = "La duración debe estar entre 1 y 1440 minutos.")]
        [Display(Name = "Duración (minutos)")]
        public int DuracionMinutos { get; set; }

        [Display(Name = "Permite atención presencial")]
        public bool PermitePresencial { get; set; } = true;

        [Display(Name = "Permite atención virtual")]
        public bool PermiteVirtual { get; set; } = true;

        [Display(Name = "Activo")]
        public bool Activo { get; set; } = true;

  
        public ICollection<Cita> Citas { get; set; }
            = new List<Cita>();


        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (!PermitePresencial && !PermiteVirtual)
            {
                yield return new ValidationResult(
                    "Debe habilitar al menos una modalidad de atención: presencial o virtual.",
                    new[]
                    {
                        nameof(PermitePresencial),
                        nameof(PermiteVirtual)
                    }
                );
            }
        }
    }
}
