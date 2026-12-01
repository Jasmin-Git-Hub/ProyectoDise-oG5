
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoLuisRebazaNeira.Models
{
    public class Usuario
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdUsuario { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombres { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Apellidos { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Correo { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Telefono { get; set; }

        public bool Activo { get; set; } = true;

        public DateTime FechaCreacion { get; set; }


        public int IdRol { get; set; }

        [ForeignKey(nameof(IdRol))]
        public Rol Rol { get; set; } = null!;

       
        public int? IdCarrera { get; set; }

        [ForeignKey(nameof(IdCarrera))]
        public Carrera? Carrera { get; set; }


        public ICollection<Consulta> Consultas { get; set; }
            = new List<Consulta>();

        public ICollection<RespuestaConsulta> RespuestasConsultas { get; set; }
            = new List<RespuestaConsulta>();

        public ICollection<SolicitudAcademica> SolicitudesAcademicas { get; set; }
            = new List<SolicitudAcademica>();

        public ICollection<HistorialSolicitud> HistorialesSolicitudes { get; set; }
            = new List<HistorialSolicitud>();

        public ICollection<DocumentoSolicitud> DocumentosSolicitudes { get; set; }
            = new List<DocumentoSolicitud>();

        public ICollection<Cita> Citas { get; set; }
            = new List<Cita>();

        public ICollection<HorarioAtencion> HorariosAtencion { get; set; }
            = new List<HorarioAtencion>();

        public ICollection<HistorialCita> HistorialesCitas { get; set; }
            = new List<HistorialCita>();
    }
}
