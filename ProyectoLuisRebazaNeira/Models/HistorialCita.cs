
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoLuisRebazaNeira.Models
{
    public class HistorialCita
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdHistorialCita { get; set; }

        // Relación N:1 con Cita
        public int IdCita { get; set; }

        [ForeignKey(nameof(IdCita))]
        public Cita Cita { get; set; } = null!;

        [StringLength(30)]
        public string? EstadoAnterior { get; set; }

        [Required]
        [StringLength(30)]
        public string EstadoNuevo { get; set; } = string.Empty;

        public DateTime? FechaHoraAnterior { get; set; }

        public DateTime? FechaHoraNueva { get; set; }

        [StringLength(20)]
        public string? ModalidadAnterior { get; set; }

        [StringLength(20)]
        public string? ModalidadNueva { get; set; }

        public int? DuracionAnterior { get; set; }

        public int? DuracionNueva { get; set; }

        public int? IdHorarioAnterior { get; set; }

        [ForeignKey(nameof(IdHorarioAnterior))]
        public HorarioAtencion? HorarioAnterior { get; set; }

        public int? IdHorarioNuevo { get; set; }

        [ForeignKey(nameof(IdHorarioNuevo))]
        public HorarioAtencion? HorarioNuevo { get; set; }

        public DateTime FechaCambio { get; set; }

        [StringLength(500)]
        public string? Observacion { get; set; }

        [Required]
        [StringLength(20)]
        public string OrigenCambio { get; set; } = string.Empty;

      
        public int? IdUsuario { get; set; }

        [ForeignKey(nameof(IdUsuario))]
        public Usuario? Usuario { get; set; }
    }
}
