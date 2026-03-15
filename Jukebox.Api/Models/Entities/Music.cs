using System.ComponentModel.DataAnnotations;

namespace Jukebox.Api.Models.Entities
{
    /// <summary>
    /// Representa uma música individual na aplicação Jukebox.
    /// </summary>
    public class Music
    {
        /// <summary>
        /// Identificador único da música.
        /// </summary>
        public Guid MusicId { get; set; }

        /// <summary>
        /// Título da música.
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Nome do artista (opcional).
        /// </summary>
        [MaxLength(150)]
        public string? Artist { get; set; }

        /// <summary>
        /// Nome do álbum (opcional).
        /// </summary>
        [MaxLength(150)]
        public string? Album { get; set; }

        /// <summary>
        /// URL para reprodução do áudio (ex.: link para ficheiro ou streaming).
        /// </summary>
        [MaxLength(500)]
        public string? AudioUrl { get; set; }

        /// <summary>
        /// Data de lançamento da música (opcional).
        /// </summary>
        public DateTime? ReleaseDate { get; set; }
    }
}
