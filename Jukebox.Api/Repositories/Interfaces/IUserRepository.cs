using Jukebox.Api.Models.Entities;

namespace Jukebox.Api.Repositories.Interfaces
{
    /// <summary>
    /// Contrato para acesso a dados de utilizadores.
    /// </summary>
    public interface IUserRepository
    {
        /// <summary>
        /// Obtém todos os utilizadores.
        /// </summary>
        Task<IEnumerable<User>> GetAllAsync();

        /// <summary>
        /// Obtém um utilizador pelo seu ID.
        /// </summary>
        Task<User?> GetByIdAsync(Guid id);

        /// <summary>
        /// Obtém um utilizador pelo seu email.
        /// </summary>
        Task<User?> GetByEmailAsync(string email);

        /// <summary>
        /// Cria um novo utilizador e devolve o respetivo ID.
        /// </summary>
        Task<Guid> CreateAsync(User user);

        /// <summary>
        /// Atualiza os dados de um utilizador existente.
        /// </summary>
        Task<bool> UpdateAsync(User user);

        /// <summary>
        /// Remove um utilizador pelo seu ID.
        /// </summary>
        Task<bool> DeleteAsync(Guid id);
    }
}
