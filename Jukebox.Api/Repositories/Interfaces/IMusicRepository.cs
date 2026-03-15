using Jukebox.Api.Models.Entities;

namespace Jukebox.Api.Repositories.Interfaces
{
    /// <summary>
    /// Contrato para acesso a dados de músicas.
    /// </summary>
    public interface IMusicRepository
    {
        /// <summary>
        /// Obtém todas as músicas existentes.
        /// </summary>
        Task<IEnumerable<Music>> GetAllAsync();

        /// <summary>
        /// Obtém uma música pelo seu identificador.
        /// </summary>
        Task<Music?> GetByIdAsync(Guid id);

        /// <summary>
        /// Cria uma nova música e devolve o respetivo ID.
        /// </summary>
        Task<Guid> CreateAsync(Music music);

        /// <summary>
        /// Atualiza os dados de uma música existente.
        /// </summary>
        Task<bool> UpdateAsync(Music music);

        /// <summary>
        /// Remove uma música pelo seu identificador.
        /// </summary>
        Task<bool> DeleteAsync(Guid id);

        /// <summary>
        /// Obtém todas as músicas de um determinado artista.
        /// </summary>
        Task<IEnumerable<Music>> GetByArtistAsync(string artist);

        /// <summary>
        /// Pesquisa músicas pelo título (match parcial).
        /// </summary>
        Task<IEnumerable<Music>> SearchByTitleAsync(string partialTitle);
    }
}
