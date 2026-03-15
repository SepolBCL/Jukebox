using Jukebox.Api.Models.Entities;

namespace Jukebox.Api.Repositories.Interfaces
{
    /// <summary>
    /// Contrato para acesso aos metadados externos de músicas.
    /// </summary>
    public interface IMusicExternalMetadataRepository
    {
        /// <summary>
        /// Obtém os metadados externos de uma música, caso existam.
        /// </summary>
        /// <param name="musicId">ID da música interna.</param>
        Task<MusicExternalMetadata?> GetByMusicIdAsync(Guid musicId);
    }
}
