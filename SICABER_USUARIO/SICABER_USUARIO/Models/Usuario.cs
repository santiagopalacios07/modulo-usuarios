using System.ComponentModel.DataAnnotations;

namespace SICABER.Models
{
    public class Usuario
    {
        [Key]
        public int IdUsuario { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string NombreCompleto { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress]
        public string Correo { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        public string Password { get; set; }

        public bool Estado { get; set; } = true; // Activo por defecto

        public string Rol { get; set; } = "Usuario"; // Administrador o Usuario
    }
}