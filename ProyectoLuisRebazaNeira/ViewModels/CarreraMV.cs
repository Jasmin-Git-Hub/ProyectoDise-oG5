
using System.ComponentModel.DataAnnotations;

namespace ProyectoLuisRebazaNeira.ViewModels
{
    public class CarreraVM
    {
        public int IdCarrera { get; set; }


        [Required(ErrorMessage = "El nombre de la carrera es obligatorio.")]
        [StringLength(100,
            ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
        public string NombreCarrera { get; set; } = string.Empty;


        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(200,
            ErrorMessage = "La descripción no puede superar los 200 caracteres.")]
        public string DescripcionCarrera { get; set; } = string.Empty;
    }
}
