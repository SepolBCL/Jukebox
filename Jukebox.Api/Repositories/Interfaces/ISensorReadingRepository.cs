using Jukebox.Api.Models.Entities;

namespace Jukebox.Api.Repositories.Interfaces
{
    /// <summary>
    /// Contrato para acesso a leituras de sensores (SensorReadings).
    /// </summary>
    public interface ISensorReadingRepository
    {
        /// <summary>
        /// Obtém todas as leituras registadas.
        /// </summary>
        Task<IEnumerable<SensorReading>> GetAllAsync();

        /// <summary>
        /// Obtém uma leitura específica pelo seu ID.
        /// </summary>
        Task<SensorReading?> GetByIdAsync(long id);

        /// <summary>
        /// Obtém todas as leituras de um ambiente.
        /// </summary>
        Task<IEnumerable<SensorReading>> GetByEnvironmentAsync(Guid environmentId);

        /// <summary>
        /// Obtém as últimas N leituras de um ambiente, ordenadas da mais recente para a mais antiga.
        /// </summary>
        Task<IEnumerable<SensorReading>> GetLatestForEnvironmentAsync(Guid environmentId, int count);

        /// <summary>
        /// Cria uma nova leitura de sensores e devolve o ID gerado.
        /// </summary>
        Task<long> CreateAsync(SensorReading reading);

        /// <summary>
        /// Atualiza uma leitura existente.
        /// </summary>
        Task<bool> UpdateAsync(SensorReading reading);

        /// <summary>
        /// Remove uma leitura pelo seu ID.
        /// </summary>
        Task<bool> DeleteAsync(long id);
    }
}
