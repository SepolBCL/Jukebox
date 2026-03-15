using Jukebox.Api.Models.Entities;

namespace Jukebox.Api.Models.DTOs
{
    /// <summary>
    /// Informação agregada sobre o estado atual de um ambiente inteligente.
    /// Junta dados internos (sensores) com informação meteorológica externa (IPMA).
    /// </summary>
    public class EnvironmentStatusDto
    {
        /// <summary>
        /// Dados base do ambiente.
        /// </summary>
        public SmartEnvironment Environment { get; set; } = default!;

        /// <summary>
        /// Última leitura de sensores registada para este ambiente (se existir).
        /// </summary>
        public SensorReading? LastReading { get; set; }

        /// <summary>
        /// Informação meteorológica externa obtida no IPMA para a cidade do ambiente.
        /// </summary>
        public WeatherInfoDto? ExternalWeather { get; set; }

        /// <summary>
        /// Mensagem informativa relativa à obtenção de dados do IPMA.
        /// Por exemplo: cidade não encontrada ou serviço temporariamente indisponível.
        /// </summary>
        public string? ExternalWeatherMessage { get; set; }
    }

/// <summary>
/// Informação meteorológica simplificada obtida a partir do IPMA.
/// </summary>
public class WeatherInfoDto
    {
        /// <summary>
        /// Nome do fornecedor de dados (ex.: IPMA).
        /// </summary>
        public string Provider { get; set; } = "IPMA";

        /// <summary>
        /// Nome da cidade utilizada na consulta ao IPMA.
        /// </summary>
        public string? City { get; set; }

        /// <summary>
        /// Temperatura mínima prevista para o dia (ºC).
        /// </summary>
        public decimal? MinTemperatureC { get; set; }

        /// <summary>
        /// Temperatura máxima prevista para o dia (ºC).
        /// </summary>
        public decimal? MaxTemperatureC { get; set; }

        /// <summary>
        /// Probabilidade de precipitação (%).
        /// </summary>
        public decimal? PrecipitationProbability { get; set; }

        /// <summary>
        /// Código IPMA do tipo de tempo (idWeatherType).
        /// </summary>
        public int? WeatherTypeId { get; set; }

        /// <summary>
        /// Descrição em português do tipo de tempo (ex.: "Céu limpo").
        /// </summary>
        public string? WeatherDescription { get; set; }
    }
}
