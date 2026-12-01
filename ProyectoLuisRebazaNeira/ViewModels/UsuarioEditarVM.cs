using System.ComponentModel.DataAnnotations;

namespace ProyectoLuisRebazaNeira.ViewModels
{
    public class UsuarioEditarVM
    {
        public int IdUsuario { get; set; }


        [Required(ErrorMessage = "Los nombres son obligatorios.")]
        [StringLength(100)]
        public string Nombres { get; set; } = string.Empty;


        [Required(ErrorMessage = "Los apellidos son obligatorios.")]
        [StringLength(100)]
        public string Apellidos { get; set; } = string.Empty;


        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
        [StringLength(150)]
        public string Correo { get; set; } = string.Empty;


        [StringLength(20)]
        public string? Telefono { get; set; }


        [Range(1, int.MaxValue,
            ErrorMessage = "Debe seleccionar un rol.")]
        public int IdRol { get; set; }


        public int? IdCarrera { get; set; }
    }
}