
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoLuisRebazaNeira.Models
{
    public class HistorialSolicitud
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdHistorial { get; set; }

        [StringLength(30)]
        public string? EstadoAnterior { get; set; }

        [Required]
        [StringLength(30)]
        public string EstadoNuevo { get; set; } = string.Empty;

        public DateTime FechaCambio { get; set; }

        [StringLength(500)]
        public string? Observacion { get; set; }

    
        public int IdSolicitud { get; set; }

        [ForeignKey(nameof(IdSolicitud))]
        public SolicitudAcademica SolicitudAcademica { get; set; } = null!;

        public int IdUsuario { get; set; }

        [ForeignKey(nameof(IdUsuario))]
        public Usuario Usuario { get; set; } = null!;
    }
}
