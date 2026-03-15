using Jukebox.Api.Models.Entities;

namespace Jukebox.Api.Repositories.Interfaces
{
    /// <summary>
    /// Contrato para acesso a dados de ambientes inteligentes (SmartEnvironment).
    /// </summary>
    public interface IEnvironmentRepository
    {
        /// <summary>
        /// Obtém todos os ambientes existentes.
        /// </summary>
        Task<IEnumerable<SmartEnvironment>> GetAllAsync();

        /// <summary>
        /// Obtém um ambiente pelo seu identificador.
        /// </summary>
        Task<SmartEnvironment?> GetByIdAsync(Guid id);

        /// <summary>
        /// Cria um novo ambiente e devolve o seu ID.
        /// </summary>
        Task<Guid> CreateAsync(SmartEnvironment env);

        /// <summary>
        /// Atualiza os dados de um ambiente existente.
        /// </summary>
        Task<bool> UpdateAsync(SmartEnvironment env);

        /// <summary>
        /// Remove um ambiente pelo seu identificador.
        /// </summary>
        Task<bool> DeleteAsync(Guid id);

        /// <summary>
        /// Obtém todos os ambientes localizados numa determinada cidade.
        /// </summary>
        Task<IEnumerable<SmartEnvironment>> GetByCityAsync(string city);
    }
}
