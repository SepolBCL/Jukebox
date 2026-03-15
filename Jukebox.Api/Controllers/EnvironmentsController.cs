using Jukebox.Api.Models.DTOs;
using Jukebox.Api.Models.Entities;
using Jukebox.Api.Repositories.Interfaces;
using Jukebox.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace Jukebox.Api.Controllers
{
    /// <summary>
    /// Endpoints para gestão de ambientes inteligentes (Smart Environments).
    /// </summary>
    /// <remarks>
    /// Todos os endpoints deste controlador requerem autenticação JWT.
    /// Se o cliente não enviar um token válido no cabeçalho
    /// <c>Authorization: Bearer &lt;token&gt;</c>, a API devolve:
    ///
    /// * <c>401 Unauthorized</c> – quando não há token ou é inválido;
    /// * <c>403 Forbidden</c> – quando o token é válido mas o utilizador
    ///   não tem permissões suficientes (por exemplo, não é ADMIN num endpoint restrito).
    /// </remarks>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EnvironmentsController : ControllerBase
    {
        private readonly IEnvironmentRepository _repository;
        private readonly ISensorReadingRepository _sensorRepository;
        private readonly IWeatherService _weatherService;

        #region Constructor

        public EnvironmentsController(
            IEnvironmentRepository repository,
            ISensorReadingRepository sensorRepository,
            IWeatherService weatherService)
        {
            _repository = repository;
            _sensorRepository = sensorRepository;
            _weatherService = weatherService;
        }

        #endregion

        #region GetAll

        /// <summary>
        /// Obtém a lista de todos os ambientes registados.
        /// </summary>
        /// <remarks>
        /// Exemplo de pedido:
        ///
        ///     GET /api/Environments
        ///
        /// Este endpoint devolve todos os ambientes, sem filtros.
        /// </remarks>
        /// <response code="200">Lista de ambientes devolvida com sucesso.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="500">Erro interno ao obter a lista de ambientes.</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<SmartEnvironment>))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<SmartEnvironment>>> GetAll()
        {
            try
            {
                var list = await _repository.GetAllAsync();
                return Ok(list);
            }
            catch
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro ao obter a lista de ambientes. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region GetById

        /// <summary>
        /// Obtém um ambiente específico pelo seu ID.
        /// </summary>
        /// <param name="id">ID do ambiente.</param>
        /// <response code="200">Ambiente encontrado.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="404">Não foi encontrado ambiente com o ID indicado.</response>
        /// <response code="500">Erro interno ao obter o ambiente.</response>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SmartEnvironment))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<SmartEnvironment>> GetById(Guid id)
        {
            try
            {
                var env = await _repository.GetByIdAsync(id);
                if (env == null)
                    return NotFound($"Não foi encontrado nenhum ambiente com o ID {id}.");

                return Ok(env);
            }
            catch
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro ao obter o ambiente. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region GetByCity

        /// <summary>
        /// Obtém todos os ambientes registados numa determinada cidade.
        /// </summary>
        /// <param name="city">Nome da cidade (ex.: Barcelos, Porto).</param>
        /// <response code="200">Lista de ambientes na cidade indicada.</response>
        /// <response code="400">Parâmetro 'city' inválido ou vazio.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="500">Erro interno ao obter ambientes pela cidade.</response>
        [HttpGet("city/{city}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<SmartEnvironment>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<SmartEnvironment>>> GetByCity(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
                return BadRequest("O parâmetro 'city' é obrigatório.");

            try
            {
                var list = await _repository.GetByCityAsync(city);
                return Ok(list);
            }
            catch
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro ao obter os ambientes da cidade indicada. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region Create

        /// <summary>
        /// Cria um novo ambiente inteligente.
        /// </summary>
        /// <remarks>
        /// Exemplo de corpo de pedido:
        ///
        ///     POST /api/Environments
        ///     {
        ///         "name": "Sala de Estudo",
        ///         "description": "Ambiente calmo para estudar",
        ///         "city": "Barcelos",
        ///         "linkedCollectionId": "aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee"
        ///     }
        ///
        /// O campo <c>EnvironmentId</c> pode ser omitido ou colocado com GUID vazio;
        /// será gerado automaticamente pelo servidor.
        /// </remarks>
        /// <param name="env">Dados do ambiente a criar.</param>
        /// <response code="201">Ambiente criado com sucesso.</response>
        /// <response code="400">Dados inválidos.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="500">Erro interno ao criar o ambiente.</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(SmartEnvironment))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<SmartEnvironment>> Create([FromBody] SmartEnvironment env)
        {
            if (!ModelState.IsValid)
                return BadRequest("Os dados enviados não são válidos. Verifique os campos obrigatórios.");

            try
            {
                var newId = await _repository.CreateAsync(env);
                env.EnvironmentId = newId;

                return CreatedAtAction(nameof(GetById), new { id = newId }, env);
            }
            catch
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro ao criar o ambiente. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region Update

        /// <summary>
        /// Atualiza um ambiente existente.
        /// </summary>
        /// <param name="id">ID do ambiente a atualizar.</param>
        /// <param name="env">Dados atualizados do ambiente.</param>
        /// <response code="204">Ambiente atualizado com sucesso.</response>
        /// <response code="400">ID do URL não corresponde ao ID do corpo, ou dados inválidos.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="404">Ambiente não encontrado.</response>
        /// <response code="500">Erro interno ao atualizar o ambiente.</response>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(Guid id, [FromBody] SmartEnvironment env)
        {
            if (id != env.EnvironmentId)
                return BadRequest("O ID indicado no URL não coincide com o ID do ambiente enviado no corpo do pedido.");

            if (!ModelState.IsValid)
                return BadRequest("Os dados enviados não são válidos. Verifique os campos obrigatórios.");

            try
            {
                var exists = await _repository.GetByIdAsync(id);
                if (exists == null)
                    return NotFound($"Não foi encontrado nenhum ambiente com o ID {id}.");

                var success = await _repository.UpdateAsync(env);
                if (!success)
                    return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "Ocorreu um erro ao atualizar o ambiente. Tente novamente mais tarde."
                    );

                return NoContent();
            }
            catch
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro ao atualizar o ambiente. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region Delete

        /// <summary>
        /// Remove um ambiente existente.
        /// </summary>
        /// <param name="id">ID do ambiente a remover.</param>
        /// <response code="204">Ambiente removido com sucesso.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="403">Token válido mas sem permissões (apenas ADMIN pode apagar ambientes).</response>
        /// <response code="404">Ambiente não encontrado.</response>
        /// <response code="500">Erro interno ao remover o ambiente.</response>
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "ADMIN")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(Guid id)
        {

            try
            {
                // Validar se existe (404)
                var exists = await _repository.GetByIdAsync(id);
                if (exists == null)
                {
                    return StatusCode(
                        StatusCodes.Status404NotFound,
                        $"Não foi encontrado nenhum ambiente com o ID {id}."
                    );
                }

                var success = await _repository.DeleteAsync(id);

                // Validar sucesso da operação (500 Lógico)
                if (!success)
                {
                    return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "Ocorreu um erro ao tentar apagar o ambiente da base de dados."
                    );
                }

                return NoContent();
            }
            catch
            {
                // Capturar Exceção (500 Crítico)
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro interno inesperado ao apagar o ambiente."
                );
            }
        }

        #endregion

        #region GetStatus

        /// <summary>
        /// Obtém o estado atual de um ambiente, combinando
        /// a última leitura de sensores com informação meteorológica externa (IPMA).
        /// </summary>
        /// <remarks>
        /// Este endpoint agrega informação de várias fontes:
        ///
        /// * Dados do ambiente (tabela <c>Environments</c>);
        /// * Última leitura de sensores (tabela <c>SensorReadings</c>);
        /// * Previsão diária do IPMA para a cidade configurada no ambiente.
        ///
        /// Se a cidade do ambiente não existir no IPMA ou ocorrer um problema
        /// ao contactar o serviço externo, o campo <c>externalWeather</c> será nulo
        /// e a propriedade <c>externalWeatherMessage</c> trará uma mensagem
        /// informativa para o cliente.
        /// </remarks>
        /// <param name="id">ID do ambiente.</param>
        /// <response code="200">Estado do ambiente devolvido com sucesso.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="404">Ambiente não encontrado.</response>
        /// <response code="500">Erro interno ao obter o estado do ambiente.</response>
        [HttpGet("{id:guid}/status")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(EnvironmentStatusDto))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<EnvironmentStatusDto>> GetStatus(Guid id)
        {
            try
            {
                var env = await _repository.GetByIdAsync(id);
                if (env == null)
                    return NotFound($"Não foi encontrado nenhum ambiente com o ID {id}.");

                // Última leitura de sensores (se existir)
                var lastReading = (await _sensorRepository
                        .GetLatestForEnvironmentAsync(id, 1))
                    .FirstOrDefault();

                WeatherInfoDto? weather = null;
                string? weatherMessage = null;

                if (string.IsNullOrWhiteSpace(env.City))
                {
                    // Não há cidade configurada - não é possível consultar IPMA
                    weatherMessage = "O ambiente não tem cidade configurada; não foi possível consultar a meteorologia no IPMA.";
                }
                else
                {
                    // Tentar obter meteorologia do IPMA
                    weather = await _weatherService.GetCurrentWeatherAsync(env.City);

                    if (weather == null)
                    {
                        // Cidade não encontrada no IPMA ou problema de rede/serviço
                        weatherMessage = $"Não foi possível obter dados de meteorologia do IPMA para a cidade '{env.City}'. " +
                                         "Verifique se o nome da cidade é válido ou tente novamente mais tarde.";
                    }
                }

                var status = new EnvironmentStatusDto
                {
                    Environment = env,
                    LastReading = lastReading,
                    ExternalWeather = weather,
                    ExternalWeatherMessage = weatherMessage
                };

                return Ok(status);
            }
            catch
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro ao obter o estado do ambiente. Tente novamente mais tarde."
                );
            }
        }

        #endregion
    }
}