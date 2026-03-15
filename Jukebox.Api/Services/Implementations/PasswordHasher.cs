using System.Security.Cryptography;
using System.Text;
using Jukebox.Api.Services.Interfaces;

namespace Jukebox.Api.Services.Implementations
{
    /// <summary>
    /// Utilitário simples para calcular e validar hashes de password.
    /// Nota: para produção, recomenda-se um algoritmo dedicado como bcrypt ou PBKDF2.
    /// </summary>
    public class PasswordHasher : IPasswordHasher
    {
        /// <summary>
        /// Calcula um hash SHA256 para a password fornecida.
        /// </summary>
        public string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        /// <summary>
        /// Verifica se uma password em texto simples corresponde ao hash armazenado.
        /// </summary>
        public bool VerifyPassword(string password, string storedHash)
        {
            var hashOfInput = HashPassword(password);
            return string.Equals(hashOfInput, storedHash, StringComparison.Ordinal);
        }
    }
}
