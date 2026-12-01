
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoLuisRebazaNeira.Models
{
    public class Cita
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdCita { get; set; }

        [Required]
        [StringLength(30)]
        public string CodigoSeguimiento { get; set; } = string.Empty;

        // Relación N:1 con TipoCita
        public int IdTipoCita { get; set; }

        [ForeignKey(nameof(IdTipoCita))]
        public TipoCita TipoCita { get; set; } = null!;

        // Horario asignado automáticamente
        public int IdHorario { get; set; }

        [ForeignKey(nameof(IdHorario))]
        public HorarioAtencion HorarioAtencion { get; set; } = null!;

        // Usuario que solicita la cita.
        // Puede ser visitante.
        public int? IdUsuario { get; set; }

        [ForeignKey(nameof(IdUsuario))]
        public Usuario? Usuario { get; set; }

        [Required]
        [StringLength(100)]
        public string NombreContacto { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string CorreoContacto { get; set; } = string.Empty;

        [StringLength(20)]
        public string? TelefonoContacto { get; set; }

        [Required]
        [StringLength(1000)]
        public string Motivo { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Modalidad { get; set; } = string.Empty;

        public DateTime FechaHoraProgramada { get; set; }

        [Range(1, 1440)]
        public int DuracionMinutos { get; set; }

        // Se calcula a partir de la fecha y duración.
        // No se almacena como columna en SQL Server.
        [NotMapped]
        public DateTime FechaHoraFinProgramada =>
            FechaHoraProgramada.AddMinutes(DuracionMinutos);

        [Required]
        [StringLength(30)]
        public string Estado { get; set; } = "Confirmada";

        [StringLength(500)]
        public string? EnlaceVirtual { get; set; }

        public DateTime FechaRegistro { get; set; }

        public ICollection<HistorialCita> HistorialCitas { get; set; }
            = new List<HistorialCita>();
    }
}
