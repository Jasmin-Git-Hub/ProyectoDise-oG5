
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoLuisRebazaNeira.Models
{
    public class HorarioAtencion
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdHorario { get; set; }

  
        public int IdUsuario { get; set; }

        [ForeignKey(nameof(IdUsuario))]
        public Usuario Usuario { get; set; } = null!;


        [Range(0, 6)]
        public int DiaSemana { get; set; }

        public TimeOnly HoraInicio { get; set; }

        public TimeOnly HoraFin { get; set; }

        [Required]
        [StringLength(20)]
        public string ModalidadDisponible { get; set; } = "Ambas";

        public bool Activo { get; set; } = true;

    
        public ICollection<Cita> Citas { get; set; }
            = new List<Cita>();

     
        [InverseProperty(nameof(HistorialCita.HorarioAnterior))]
        public ICollection<HistorialCita> HistorialesComoHorarioAnterior { get; set; }
            = new List<HistorialCita>();

        [InverseProperty(nameof(HistorialCita.HorarioNuevo))]
        public ICollection<HistorialCita> HistorialesComoHorarioNuevo { get; set; }
            = new List<HistorialCita>();
    }
}
