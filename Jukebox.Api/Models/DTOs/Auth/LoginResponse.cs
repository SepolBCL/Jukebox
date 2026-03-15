namespace Jukebox.Api.Models.DTOs.Auth
{
    /// <summary>
    /// Resposta de autenticação contendo o token JWT.
    /// </summary>
    public class LoginResponse
    {
        /// <summary>
        /// Token JWT que deve ser enviado no cabeçalho Authorization: Bearer token.
        /// </summary>
        public string Token { get; set; } = string.Empty;

        /// <summary>
        /// Identificador único associado ao utilizador.
        /// </summary>
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Data/hora de expiração do token (UTC).
        /// </summary>
        public DateTime ExpiresAtUtc { get; set; }

        /// <summary>
        /// Nome do utilizador autenticado.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Email do utilizador autenticado.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Role do utilizador (ex.: ADMIN ou USER).
        /// </summary>
        public string Role { get; set; } = string.Empty;
    }
}
