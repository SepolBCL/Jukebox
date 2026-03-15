using System.ComponentModel.DataAnnotations;

namespace Jukebox.Api.Models.Entities
{
    /// <summary>
    /// Representa um ambiente físico inteligente (ex.: sala de estudo, ginásio),
    /// associado a sensores e a uma coleção de músicas.
    /// </summary>
    public class SmartEnvironment
    {
        /// <summary>
        /// Identificador único do ambiente.
        /// </summary>
        public Guid EnvironmentId { get; set; }

        /// <summary>
        /// Nome do ambiente (ex.: "Sala de Estudo", "Ginásio").
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Descrição textual do ambiente (opcional).
        /// </summary>
        [MaxLength(250)]
        public string? Description { get; set; }

        /// <summary>
        /// Cidade ou localização base do ambiente (usada para obter dados de meteorologia).
        /// </summary>
        [MaxLength(100)]
        public string? City { get; set; }

        /// <summary>
        /// Identificador da coleção de músicas associada ao ambiente (playlist base).
        /// </summary>
        public Guid? LinkedCollectionId { get; set; }
    }
}
