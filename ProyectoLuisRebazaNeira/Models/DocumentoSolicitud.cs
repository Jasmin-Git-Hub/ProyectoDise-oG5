
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoLuisRebazaNeira.Models
{
    public class DocumentoSolicitud
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdDocumento { get; set; }

        [Required]
        [StringLength(255)]
        public string NombreOriginal { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string RutaAlmacenamiento { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string TipoMime { get; set; } = string.Empty;

        public long TamanoBytes { get; set; }

        public DateTime FechaSubida { get; set; }


        public int IdSolicitud { get; set; }

        [ForeignKey(nameof(IdSolicitud))]
        public SolicitudAcademica SolicitudAcademica { get; set; } = null!;

        public int IdUsuario { get; set; }

        [ForeignKey(nameof(IdUsuario))]
        public Usuario Usuario { get; set; } = null!;
    }
}
