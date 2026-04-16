using System.ComponentModel.DataAnnotations;

// DTOs de autenticación/identidad: lo que se manda a /Login y /Registrar
// y lo que devuelve el backend con el JWT listo para usar.
namespace RecetArreWeb.DTOs
{
    /// <summary>
    /// Email + password que el usuario ingresa en login o registro.
    /// Incluye DataAnnotations para que EditForm valide en el cliente.
    /// </summary>
    public class CredencialesUsuario
    {
        [Required(ErrorMessage = "El email es requerido")]
        [EmailAddress(ErrorMessage = "El email no es válido")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es requerida")]
        [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres")]
        public string Password { get; set; } = string.Empty;
    }

    /// <summary>
    /// Respuesta del backend tras un login/registro/renovación exitoso:
    /// el JWT firmado, su fecha de expiración y el id del usuario.
    /// </summary>
    public class RespuestaAutenticacion
    {
        public string Token { get; set; } = string.Empty;
        public DateTime Expiracion { get; set; }
        public string UsuarioId { get; set; } = string.Empty;
    }
}
