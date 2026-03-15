using Jukebox.Api.Models.DTOs.Auth;

namespace Jukebox.Api.Services.Interfaces
{
    /// <summary>
    /// Serviço responsável por autenticar utilizadores e gerar tokens JWT.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Tenta autenticar um utilizador com email e password.
        /// </summary>
        /// <returns>LoginResponse com token ou null se falhar.</returns>
        Task<LoginResponse?> AuthenticateAsync(string email, string password);
    }
}
