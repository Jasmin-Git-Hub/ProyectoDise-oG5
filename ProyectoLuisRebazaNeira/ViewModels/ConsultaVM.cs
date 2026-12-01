
using System.ComponentModel.DataAnnotations;

namespace ProyectoLuisRebazaNeira.ViewModels
{
    public class ConsultaVM
    {
        [Required(ErrorMessage = "El asunto es obligatorio.")]
        [StringLength(150,
            ErrorMessage = "El asunto no puede superar los 150 caracteres.")]
        public string Asunto { get; set; } = string.Empty;


        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(1000,
            ErrorMessage = "La descripción no puede superar los 1000 caracteres.")]
        public string Descripcion { get; set; } = string.Empty;


        [Required(ErrorMessage = "El nombre de contacto es obligatorio.")]
        [StringLength(100,
            ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
        public string NombreContacto { get; set; } = string.Empty;


        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido.")]
        [StringLength(150,
            ErrorMessage = "El correo no puede superar los 150 caracteres.")]
        public string CorreoContacto { get; set; } = string.Empty;


        [StringLength(20,
            ErrorMessage = "El teléfono no puede superar los 20 caracteres.")]
        public string? TelefonoContacto { get; set; }
    }
}
