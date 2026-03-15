using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Jukebox.Api.Models.Entities;
using Jukebox.Api.Repositories.Interfaces;
using Jukebox.Api.Services.Interfaces;

namespace Jukebox.Api.Soap
{
    /// <summary>
    /// Implementação do serviço SOAP da Jukebox.
    /// Reutiliza os mesmos repositórios e serviços da API REST.
    /// </summary>
    public class JukeboxSoapService : IJukeboxSoapService
    {
        private readonly IEnvironmentRepository _environmentRepository;
        private readonly ISensorReadingRepository _sensorReadingRepository;
        private readonly IMusicRepository _musicRepository;
        private readonly IWeatherService _weatherService;

        public JukeboxSoapService(
            IEnvironmentRepository environmentRepository,
            ISensorReadingRepository sensorReadingRepository,
            IMusicRepository musicRepository,
            IWeatherService weatherService)
        {
            _environmentRepository = environmentRepository;
            _sensorReadingRepository = sensorReadingRepository;
            _musicRepository = musicRepository;
            _weatherService = weatherService;
        }

        public async Task<EnvironmentStatusSoapDto?> GetEnvironmentStatusAsync(Guid environmentId)
        {
            var env = await _environmentRepository.GetByIdAsync(environmentId);
            if (env == null)
                return null;

            var lastReading = (await _sensorReadingRepository
                    .GetLatestForEnvironmentAsync(environmentId, 1))
                .FirstOrDefault();

            WeatherInfoSoapDto? weatherSoap = null;
            string? weatherMessage = null;

            if (string.IsNullOrWhiteSpace(env.City))
            {
                weatherMessage = "O ambiente não tem cidade configurada; não foi possível consultar a meteorologia no IPMA.";
            }
            else
            {
                try
                {
                    var weather = await _weatherService.GetCurrentWeatherAsync(env.City);

                    if (weather == null)
                    {
                        weatherMessage =
                            $"Não foi possível obter dados de meteorologia do IPMA para a cidade '{env.City}'. " +
                            "Verifique se o nome da cidade é válido ou tente novamente mais tarde.";
                    }
                    else
                    {
                        weatherSoap = new WeatherInfoSoapDto
                        {
                            Provider = weather.Provider,
                            // Se a API do tempo não devolver o nome, usa o nome do ambiente
                            City = weather.City ?? env.City,
                            MinTemperatureC = weather.MinTemperatureC,
                            MaxTemperatureC = weather.MaxTemperatureC,
                            PrecipitationProbability = weather.PrecipitationProbability,
                            WeatherTypeId = weather.WeatherTypeId,
                            WeatherDescription = weather.WeatherDescription
                        };
                    }
                }
                catch
                {
                    weatherMessage =
                        $"Ocorreu um erro ao contactar o serviço de meteorologia (IPMA) para a cidade '{env.City}'. " +
                        "Tente novamente mais tarde.";
                }
            }

            return new EnvironmentStatusSoapDto
            {
                EnvironmentId = env.EnvironmentId,
                Name = env.Name,
                City = env.City,
                LastReadingTimestamp = lastReading?.Timestamp,
                Temperature = lastReading?.Temperature,
                Humidity = lastReading?.Humidity,
                Light = lastReading?.Light,
                ExternalWeather = weatherSoap,
                ExternalWeatherMessage = weatherMessage
            };
        }

        public async Task<List<SensorReadingSoapDto>> GetLatestReadingsAsync(Guid environmentId, int count)
        {
            if (count <= 0)
                count = 1;

            var env = await _environmentRepository.GetByIdAsync(environmentId);
            if (env == null)
                return new List<SensorReadingSoapDto>();

            var readings = await _sensorReadingRepository.GetLatestForEnvironmentAsync(environmentId, count);

            return readings
                .Select(ToSensorReadingSoapDto)
                .ToList();
        }

        public async Task<List<EnvironmentSoapDto>> SearchEnvironmentsByNameAsync(string name)
        {
            var all = await _environmentRepository.GetAllAsync();

            if (string.IsNullOrWhiteSpace(name))
                return all.Select(ToEnvironmentSoapDto).ToList();

            var filter = name.Trim();

            return all
                .Where(e => !string.IsNullOrEmpty(e.Name) &&
                            e.Name.Contains(filter, StringComparison.OrdinalIgnoreCase))
                .Select(ToEnvironmentSoapDto)
                .ToList();
        }

        public async Task<List<MusicSoapDto>> SearchMusicsByTitleAsync(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return new List<MusicSoapDto>();

            var musics = await _musicRepository.SearchByTitleAsync(title);
            return musics.Select(ToMusicSoapDto).ToList();
        }

        public async Task<List<MusicSoapDto>> SearchMusicsByArtistAsync(string artistName)
        {
            if (string.IsNullOrWhiteSpace(artistName))
                return new List<MusicSoapDto>();

            var musics = await _musicRepository.GetByArtistAsync(artistName);
            return musics.Select(ToMusicSoapDto).ToList();
        }

        /// <summary>
        /// Atualiza o ambiente especificado com os novos valores fornecidos no pedido de atualização.
        /// </summary>
        /// <remarks>Se o <paramref name="environmentId"/> não corresponder a um ambiente existente,
        /// a operação falha e devolve um resultado com <see langword="Success"/> definido como <see langword="false"/>. Apenas os
        /// campos fornecidos com valores não nulos e não vazios em <paramref name="update"/> são aplicados ao
        /// ambiente.</remarks>
        /// <param name="environmentId">O identificador único do ambiente a atualizar. Não pode ser <see cref="Guid.Empty"/>.</param>
        /// <param name="update">Um <see cref="EnvironmentUpdateRequestSoapDto"/> que contém os novos valores a aplicar. Apenas os campos não nulos e
        /// não vazios serão atualizados. Se <paramref name="update"/> for <see langword="null"/>, não são aplicadas
        /// alterações.</param>
        /// <returns>Um <see cref="UpdateEnvironmentResultSoapDto"/> que indica se a atualização foi bem-sucedida. Se for bem-sucedida,
        /// o resultado inclui os dados do ambiente atualizado; caso contrário, contém uma mensagem de erro.</returns>
        public async Task<UpdateEnvironmentResultSoapDto> UpdateEnvironmentAsync(
            Guid environmentId,
            EnvironmentUpdateRequestSoapDto update
            )
        {
            if (environmentId == Guid.Empty)
                return new UpdateEnvironmentResultSoapDto { Success = false, Message = "environmentId inválido." };

            var env = await _environmentRepository.GetByIdAsync(environmentId);
            if (env == null)
                return new UpdateEnvironmentResultSoapDto { Success = false, Message = "Environment não encontrado." };

            if (update != null)
            {
                if (!string.IsNullOrWhiteSpace(update.Name))
                    env.Name = update.Name.Trim();

                if (!string.IsNullOrWhiteSpace(update.Description))
                    env.Description = update.Description.Trim();

                if (!string.IsNullOrWhiteSpace(update.City))
                    env.City = update.City.Trim();
            }

            await _environmentRepository.UpdateAsync(env);

            return new UpdateEnvironmentResultSoapDto
            {
                Success = true,
                Message = "Environment atualizado com sucesso.",
                Environment = new EnvironmentSoapDto
                {
                    EnvironmentId = env.EnvironmentId,
                    Name = env.Name,
                    Description = env.Description,
                    City = env.City
                }
            };
        }

        /// <summary>
        /// Cria um novo ambiente com os valores fornecidos.
        /// </summary>
        /// <remarks>Se o campo <c>Name</c> não for fornecido ou vier vazio, a operação falha e devolve
        /// um resultado com <see langword="Success"/> definido como <see langword="false"/>. Campos opcionais vazios
        /// (por exemplo, <c>&lt;City&gt;&lt;/City&gt;</c>) são ignorados e não são persistidos (ficam <see langword="null"/>).</remarks>
        /// <param name="create">Um <see cref="EnvironmentCreateRequestSoapDto"/> com os dados do novo ambiente.</param>
        /// <returns>Um <see cref="CreateEnvironmentResultSoapDto"/> que indica se a criação foi bem-sucedida. Se for bem-sucedida,
        /// o resultado inclui os dados do ambiente criado; caso contrário, contém uma mensagem de erro.</returns>
        public async Task<CreateEnvironmentResultSoapDto> CreateEnvironmentAsync(EnvironmentCreateRequestSoapDto create)
        {
            if (create == null)
                return new CreateEnvironmentResultSoapDto { Success = false, Message = "Pedido inválido." };

            if (string.IsNullOrWhiteSpace(create.Name))
                return new CreateEnvironmentResultSoapDto { Success = false, Message = "O campo Name é obrigatório." };

            var env = new SmartEnvironment
            {
                EnvironmentId = Guid.NewGuid(),
                Name = create.Name.Trim(),
                Description = string.IsNullOrWhiteSpace(create.Description) ? null : create.Description.Trim(),
                City = string.IsNullOrWhiteSpace(create.City) ? null : create.City.Trim()
            };

            await _environmentRepository.CreateAsync(env);

            return new CreateEnvironmentResultSoapDto
            {
                Success = true,
                Message = "Environment criado com sucesso.",
                Environment = new EnvironmentSoapDto
                {
                    EnvironmentId = env.EnvironmentId,
                    Name = env.Name,
                    Description = env.Description,
                    City = env.City
                }
            };
        }

        /// <summary>
        /// Remove (apaga) o ambiente especificado.
        /// </summary>
        /// <remarks>Se o <paramref name="environmentId"/> não corresponder a um ambiente existente, a operação falha e devolve
        /// um resultado com <see langword="Success"/> definido como <see langword="false"/>.</remarks>
        /// <param name="environmentId">O identificador único do ambiente a remover. Não pode ser <see cref="Guid.Empty"/>.</param>
        /// <returns>Um <see cref="DeleteEnvironmentResultSoapDto"/> que indica se a remoção foi bem-sucedida. Se for bem-sucedida,
        /// o resultado inclui o identificador do ambiente removido; caso contrário, contém uma mensagem de erro.</returns>
        public async Task<DeleteEnvironmentResultSoapDto> DeleteEnvironmentAsync(Guid environmentId)
        {
            if (environmentId == Guid.Empty)
                return new DeleteEnvironmentResultSoapDto { Success = false, Message = "environmentId inválido." };

            var env = await _environmentRepository.GetByIdAsync(environmentId);
            if (env == null)
                return new DeleteEnvironmentResultSoapDto { Success = false, Message = "Environment não encontrado." };

            await _environmentRepository.DeleteAsync(environmentId);

            return new DeleteEnvironmentResultSoapDto
            {
                Success = true,
                Message = "Environment removido com sucesso.",
                DeletedEnvironmentId = environmentId
            };
        }

        // ---------- Métodos auxiliares ----------

        private static EnvironmentSoapDto ToEnvironmentSoapDto(SmartEnvironment env)
        {
            return new EnvironmentSoapDto
            {
                EnvironmentId = env.EnvironmentId,
                Name = env.Name,
                Description = env.Description,
                City = env.City
            };
        }

        private static MusicSoapDto ToMusicSoapDto(Music music)
        {
            return new MusicSoapDto
            {
                MusicId = music.MusicId,
                Title = music.Title,
                Artist = music.Artist,
                Album = music.Album,
                ReleaseDate = music.ReleaseDate
            };
        }

        private static SensorReadingSoapDto ToSensorReadingSoapDto(SensorReading r)
        {
            return new SensorReadingSoapDto
            {
                ReadingId = r.ReadingId,
                EnvironmentId = r.EnvironmentId,
                Timestamp = r.Timestamp,
                Temperature = r.Temperature,
                Humidity = r.Humidity,
                Light = r.Light
            };
        }
    }
}
