using Jukebox.Api.Models.Entities;

namespace Jukebox.Api.Repositories.Interfaces
{
    public interface ICollectionRepository
    {
        Task<IEnumerable<MusicCollection>> GetAllAsync();
        Task<MusicCollection?> GetByIdAsync(Guid id);
        Task<Guid> CreateAsync(MusicCollection collection);
        Task<bool> UpdateAsync(MusicCollection collection);
        Task<bool> DeleteAsync(Guid id);

        /// <summary>
        /// Obtém as coleções de um determinado utilizador.
        /// </summary>
        Task<IEnumerable<MusicCollection>> GetByOwnerAsync(Guid ownerId);

        /// <summary>
        /// Pesquisa coleções pelo título.
        /// </summary>
        Task<IEnumerable<MusicCollection>> SearchByTitleAsync(string partialTitle);
    }
}
