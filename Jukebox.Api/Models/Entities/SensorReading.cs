using System.ComponentModel.DataAnnotations;

namespace Jukebox.Api.Models.Entities
{
    /// <summary>
    /// Representa uma leitura de sensores num ambiente inteligente
    /// (temperatura, humidade, luminosidade, etc.).
    /// </summary>
    public class SensorReading
    {
        /// <summary>
        /// Identificador único da leitura (chave primária).
        /// </summary>
        public long ReadingId { get; set; }

        /// <summary>
        /// Identificador do ambiente a que a leitura pertence.
        /// </summary>
        [Required]
        public Guid EnvironmentId { get; set; }

        /// <summary>
        /// Instante em que a leitura foi registada.
        /// </summary>
        [Required]
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// Temperatura medida (ºC).
        /// </summary>
        public decimal? Temperature { get; set; }

        /// <summary>
        /// Humidade relativa (%).
        /// </summary>
        public decimal? Humidity { get; set; }

        /// <summary>
        /// Nível de luminosidade (lux ou escala 0–1023).
        /// </summary>
        public decimal? Light { get; set; }
    }
}
