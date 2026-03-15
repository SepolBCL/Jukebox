using Jukebox.Api.Models.DTOs;

namespace Jukebox.Api.Services.Interfaces
{
    /// <summary>
    /// Serviço para obter informação meteorológica de um fornecedor externo (IPMA).
    /// </summary>
    public interface IWeatherService
    {
        /// <summary>
        /// Obtém a meteorologia atual (para hoje) para uma determinada cidade de Portugal,
        /// utilizando os dados de previsão diária do IPMA.
        /// </summary>
        /// <param name="city">Nome da cidade (ex.: "Porto", "Lisboa").</param>
        Task<WeatherInfoDto?> GetCurrentWeatherAsync(string city);
    }
}
