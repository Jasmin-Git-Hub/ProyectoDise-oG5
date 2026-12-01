using System.ComponentModel.DataAnnotations;

namespace ProyectoLuisRebazaNeira.ViewModels
{
    public class UsuarioVM
    {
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


        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;


        [Required(ErrorMessage = "Debe confirmar la contraseña.")]
        [Compare("Password",
            ErrorMessage = "Las contraseñas no coinciden.")]
        [DataType(DataType.Password)]
        public string ConfirmarPassword { get; set; } = string.Empty;


        [StringLength(20)]
        public string? Telefono { get; set; }


        [Range(1, int.MaxValue,
            ErrorMessage = "Debe seleccionar un rol.")]
        public int IdRol { get; set; }


        public int? IdCarrera { get; set; }
    }
}