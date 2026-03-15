using System.ComponentModel.DataAnnotations;

namespace Jukebox.Api.Models.Entities
{
    /// <summary>
    /// Metadados externos de uma música, obtidos a partir de serviços de terceiros
    /// (ex.: Spotify, LastFM).
    /// </summary>
    public class MusicExternalMetadata
    {
        /// <summary>
        /// ID da música na tabela interna de Musics.
        /// </summary>
        [Key]
        public Guid MusicId { get; set; }

        /// <summary>
        /// Identificador da música no fornecedor externo (ex.: Spotify ID).
        /// </summary>
        [MaxLength(200)]
        public string? ExternalId { get; set; }

        /// <summary>
        /// Nome do fornecedor externo (ex.: Spotify, LastFM).
        /// </summary>
        [MaxLength(50)]
        public string? Provider { get; set; }

        /// <summary>
        /// Género musical associado à música (segundo o fornecedor externo).
        /// </summary>
        [MaxLength(100)]
        public string? Genre { get; set; }

        /// <summary>
        /// URL da imagem de capa/álbum fornecida pelo serviço externo.
        /// </summary>
        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        /// <summary>
        /// URL para pré-visualização/preview da música (quando disponível).
        /// </summary>
        [MaxLength(500)]
        public string? PreviewUrl { get; set; }
    }
}
