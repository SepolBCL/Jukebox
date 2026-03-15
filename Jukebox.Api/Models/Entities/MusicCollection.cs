using System.ComponentModel.DataAnnotations;

namespace Jukebox.Api.Models.Entities
{
    /// <summary>
    /// Representa uma coleção de músicas do utilizador.
    /// </summary>
    public class MusicCollection
    {
        /// <summary>
        /// Identificador único da coleção.
        /// </summary>
        public Guid CollectionId { get; set; }

        /// <summary>
        /// Título da coleção (ex.: Playlist Chill, Rock Clássico).
        /// </summary>
        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Estilo ou género associado à coleção (opcional).
        /// </summary>
        [MaxLength(100)]
        public string? Style { get; set; }

        /// <summary>
        /// ID do utilizador proprietário da coleção.
        /// </summary>
        [Required]
        public Guid OwnerId { get; set; }
    }
}
