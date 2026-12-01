
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoLuisRebazaNeira.Models
{
    public class SolicitudAcademica
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdSolicitud { get; set; }

        [Required]
        [StringLength(100)]
        public string TipoSolicitud { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Descripcion { get; set; } = string.Empty;

        public DateTime FechaRegistro { get; set; }

        [Required]
        [StringLength(30)]
        public string Estado { get; set; } = "Registrada";

        public int IdUsuario { get; set; }

        [ForeignKey(nameof(IdUsuario))]
        public Usuario Usuario { get; set; } = null!;

        public ICollection<HistorialSolicitud> HistorialSolicitudes { get; set; }
            = new List<HistorialSolicitud>();

        public ICollection<DocumentoSolicitud> DocumentosSolicitudes { get; set; }
            = new List<DocumentoSolicitud>();
    }
}
