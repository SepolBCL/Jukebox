using Jukebox.Api.Models.Entities;

namespace Jukebox.Api.Repositories.Interfaces
{
    /// <summary>
    /// Contrato para gerir a relação entre coleções e músicas (tabela CollectionMusics).
    /// </summary>
    public interface ICollectionMusicRepository
    {
        /// <summary>
        /// Obtém todas as músicas que pertencem a uma determinada coleção.
        /// </summary>
        Task<IEnumerable<Music>> GetMusicsForCollectionAsync(Guid collectionId);

        /// <summary>
        /// Adiciona uma música a uma coleção.
        /// </summary>
        Task<bool> AddMusicToCollectionAsync(Guid collectionId, Guid musicId);

        /// <summary>
        /// Remove uma música de uma coleção.
        /// </summary>
        Task<bool> RemoveMusicFromCollectionAsync(Guid collectionId, Guid musicId);

        /// <summary>
        /// Verifica se uma música já está associada a uma coleção.
        /// </summary>
        Task<bool> ExistsAsync(Guid collectionId, Guid musicId);
    }
}
