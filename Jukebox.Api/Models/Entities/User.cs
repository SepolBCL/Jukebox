using System.ComponentModel.DataAnnotations;

namespace Jukebox.Api.Models.Entities
{
    /// <summary>
    /// Representa um utilizador da aplicação Jukebox.
    /// </summary>
    public class User
    {
        /// <summary>
        /// Identificador único do utilizador.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Nome completo do utilizador.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Endereço de email do utilizador.
        /// </summary>
        [Required]
        [MaxLength(200)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Hash da password do utilizador.
        /// Deve ser sempre um hash seguro e nunca a password em texto simples.
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string PasswordHash { get; set; } = string.Empty;

        /// <summary>
        /// Perfil de permissões do utilizador (ex.: ADMIN, USER).
        /// </summary>
        [Required]
        [MaxLength(20)]
        public string Role { get; set; } = "USER";
    }
}
