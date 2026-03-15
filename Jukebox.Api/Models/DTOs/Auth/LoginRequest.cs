using System.ComponentModel.DataAnnotations;

namespace Jukebox.Api.Models.DTOs.Auth
{
    /// <summary>
    /// Pedido de autenticação (login) via email e password.
    /// </summary>
    public class LoginRequest
    {
        /// <summary>
        /// Endereço de email do utilizador.
        /// </summary>
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Password em texto simples enviada pelo cliente.
        /// </summary>
        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
