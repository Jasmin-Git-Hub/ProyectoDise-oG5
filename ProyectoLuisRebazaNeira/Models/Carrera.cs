using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoLuisRebazaNeira.Models
{
    public class Carrera
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdCarrera { get; set; }

        [Required(ErrorMessage = "El nombre de la carrera es obligatorio.")]
        [StringLength(100)]
        public string NombreCarrera { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(200)]
        public string DescripcionCarrera { get; set; } = string.Empty;

        public bool Activa { get; set; } = true;

        public ICollection<Usuario> Usuarios { get; set; }
            = new List<Usuario>();
    }
}
