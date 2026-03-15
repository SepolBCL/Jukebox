using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Jukebox.Api.Models.DTOs;
using Jukebox.Api.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace Jukebox.Api.Services.Implementations
{
    /// <summary>
    /// Implementação de serviço de meteorologia baseada nos dados abertos do IPMA.
    /// </summary>
    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<WeatherService> _logger;

        private List<IpmaLocation>? _locationsCache;
        private List<IpmaWeatherType>? _weatherTypesCache;

        public WeatherService(HttpClient httpClient, ILogger<WeatherService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        /// <inheritdoc />
        public async Task<WeatherInfoDto?> GetCurrentWeatherAsync(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
                return null;

            // 1) Resolver nome da cidade para globalIdLocal (IPMA)
            var locations = await GetLocationsAsync();
            if (locations == null || locations.Count == 0)
                return null;

            var location = locations
                .FirstOrDefault(l => string.Equals(l.Local, city,
                    StringComparison.OrdinalIgnoreCase));

            if (location == null)
            {
                _logger.LogWarning("IPMA: cidade '{City}' não encontrada em distrits-islands.json", city);
                return null;
            }

            // 2) Obter previsão diária para esse globalIdLocal
            var forecast = await GetForecastForLocationAsync(location.GlobalIdLocal);
            if (forecast?.Data == null || forecast.Data.Count == 0)
                return null;

            // IPMA devolve 5 dias de previsão. Vamos escolher o dia de hoje (ou o primeiro disponível).
            var todayStr = DateTime.UtcNow.Date.ToString("yyyy-MM-dd");
            var todayForecast = forecast.Data
                .FirstOrDefault(d => d.ForecastDate == todayStr)
                ?? forecast.Data[0];

            // 3) Mapear idWeatherType para descrição PT
            var weatherTypes = await GetWeatherTypesAsync();
            string? descPt = weatherTypes?
                .FirstOrDefault(w => w.IdWeatherType == todayForecast.IdWeatherType)?
                .DescWeatherTypePT;

            return new WeatherInfoDto
            {
                Provider = "IPMA",
                City = location.Local,
                MinTemperatureC = ParseDecimal(todayForecast.TMin),
                MaxTemperatureC = ParseDecimal(todayForecast.TMax),
                PrecipitationProbability = ParseDecimal(todayForecast.PrecipitaProb),
                WeatherTypeId = todayForecast.IdWeatherType,
                WeatherDescription = descPt
            };
        }

        #region Métodos privados de apoio

        private async Task<List<IpmaLocation>?> GetLocationsAsync()
        {
            if (_locationsCache != null)
                return _locationsCache;

            try
            {
                var response = await _httpClient
                    .GetFromJsonAsync<IpmaLocationsResponse>("http://api.ipma.pt/open-data/distrits-islands.json");

                _locationsCache = response?.Data ?? new List<IpmaLocation>();
                return _locationsCache;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter lista de localidades do IPMA.");
                return null;
            }
        }

        private async Task<IpmaForecastResponse?> GetForecastForLocationAsync(int globalIdLocal)
        {
            var url = $"http://api.ipma.pt/open-data/forecast/meteorology/cities/daily/{globalIdLocal}.json";

            try
            {
                return await _httpClient.GetFromJsonAsync<IpmaForecastResponse>(url);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter previsão IPMA para globalIdLocal {Id}.", globalIdLocal);
                return null;
            }
        }

        private async Task<List<IpmaWeatherType>?> GetWeatherTypesAsync()
        {
            if (_weatherTypesCache != null)
                return _weatherTypesCache;

            try
            {
                var response = await _httpClient
                    .GetFromJsonAsync<IpmaWeatherTypesResponse>("http://api.ipma.pt/open-data/weather-type-classe.json");

                _weatherTypesCache = response?.Data ?? new List<IpmaWeatherType>();
                return _weatherTypesCache;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter tabela de tipos de tempo do IPMA.");
                return null;
            }
        }

        private static decimal? ParseDecimal(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var d))
                return d;

            return null;
        }

        #endregion

        #region DTOs internos para desserializar IPMA

        private class IpmaLocationsResponse
        {
            [JsonPropertyName("data")]
            public List<IpmaLocation> Data { get; set; } = new();
        }

        private class IpmaLocation
        {
            [JsonPropertyName("globalIdLocal")]
            public int GlobalIdLocal { get; set; }

            [JsonPropertyName("local")]
            public string Local { get; set; } = string.Empty;
        }

        private class IpmaForecastResponse
        {
            [JsonPropertyName("data")]
            public List<IpmaForecastDay> Data { get; set; } = new();

            [JsonPropertyName("globalIdLocal")]
            public int GlobalIdLocal { get; set; }
        }

        private class IpmaForecastDay
        {
            [JsonPropertyName("forecastDate")]
            public string ForecastDate { get; set; } = string.Empty;

            [JsonPropertyName("tMin")]
            public string TMin { get; set; } = string.Empty;

            [JsonPropertyName("tMax")]
            public string TMax { get; set; } = string.Empty;

            [JsonPropertyName("precipitaProb")]
            public string PrecipitaProb { get; set; } = string.Empty;

            [JsonPropertyName("idWeatherType")]
            public int IdWeatherType { get; set; }
        }

        private class IpmaWeatherTypesResponse
        {
            [JsonPropertyName("data")]
            public List<IpmaWeatherType> Data { get; set; } = new();
        }

        private class IpmaWeatherType
        {
            [JsonPropertyName("idWeatherType")]
            public int IdWeatherType { get; set; }

            [JsonPropertyName("descWeatherTypePT")]
            public string DescWeatherTypePT { get; set; } = string.Empty;
        }

        #endregion
    }
}
