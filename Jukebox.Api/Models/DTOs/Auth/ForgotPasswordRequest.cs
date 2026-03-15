namespace Jukebox.Api.Models.DTOs.Auth
{
    public class ForgotPasswordRequest
    {
        /// <summary>
        /// Endereço de email do utilizador.
        /// </summary>
        public string Email { get; set; } = string.Empty;
    }
}
