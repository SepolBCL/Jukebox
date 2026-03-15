using Jukebox.Api.Models.Entities;
using Jukebox.Api.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jukebox.Api.Controllers
{
    /// <summary>
    /// Endpoints para gestão de leituras de sensores (IoT) em ambientes inteligentes.
    /// </summary>
    /// <remarks>
    /// Todos os endpoints deste controlador requerem autenticação JWT.
    /// Se o cliente não enviar um token válido no cabeçalho
    /// <c>Authorization: Bearer &lt;token&gt;</c>, a API devolve:
    ///
    /// * <c>401 Unauthorized</c> – quando não há token ou é inválido;
    /// * <c>403 Forbidden</c> – quando o token é válido mas o utilizador
    ///   não tem permissões suficientes (por exemplo, não é ADMIN em endpoints restritos).
    /// </remarks>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // qualquer utilizador autenticado
    public class SensorReadingsController : ControllerBase
    {
        private readonly ISensorReadingRepository _repository;
        private readonly IEnvironmentRepository _environmentRepository;

        #region Constructor

        public SensorReadingsController(
            ISensorReadingRepository repository,
            IEnvironmentRepository environmentRepository)
        {
            _repository = repository;
            _environmentRepository = environmentRepository;
        }

        #endregion

        #region GetAll

        /// <summary>
        /// Obtém todas as leituras de sensores registadas.
        /// </summary>
        /// <remarks>
        /// Este endpoint é útil para debug e administração. Em cenários reais,
        /// recomenda-se usar os filtros por ambiente ou pelas últimas leituras.
        /// </remarks>
        /// <response code="200">Lista de leituras devolvida com sucesso.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="500">Erro interno ao obter as leituras.</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<SensorReading>))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<SensorReading>>> GetAll()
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
                    "Ocorreu um erro ao obter a lista de leituras de sensores. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region GetById

        /// <summary>
        /// Obtém uma leitura de sensores específica pelo seu ID.
        /// </summary>
        /// <param name="id">ID da leitura (ReadingId).</param>
        /// <response code="200">Leitura encontrada.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="404">Leitura não encontrada.</response>
        /// <response code="500">Erro interno ao obter a leitura.</response>
        [HttpGet("{id:long}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SensorReading))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<SensorReading>> GetById(long id)
        {
            try
            {
                var reading = await _repository.GetByIdAsync(id);
                if (reading == null)
                    return NotFound($"Não foi encontrada nenhuma leitura com o ID {id}.");

                return Ok(reading);
            }
            catch
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro ao obter a leitura de sensores. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region GetByEnvironment

        /// <summary>
        /// Obtém todas as leituras de sensores para um determinado ambiente.
        /// </summary>
        /// <param name="environmentId">ID do ambiente.</param>
        /// <response code="200">Lista de leituras do ambiente devolvida.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="404">Ambiente não encontrado.</response>
        /// <response code="500">Erro interno ao obter as leituras do ambiente.</response>
        [HttpGet("environment/{environmentId:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<SensorReading>))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<SensorReading>>> GetByEnvironment(Guid environmentId)
        {
            try
            {
                var env = await _environmentRepository.GetByIdAsync(environmentId);
                if (env == null)
                    return NotFound($"Não existe nenhum ambiente com o ID {environmentId}.");

                var readings = await _repository.GetByEnvironmentAsync(environmentId);
                return Ok(readings);
            }
            catch
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro ao obter as leituras para o ambiente indicado. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region GetLatestForEnvironment

        /// <summary>
        /// Obtém as últimas N leituras de sensores para um ambiente.
        /// </summary>
        /// <param name="environmentId">ID do ambiente.</param>
        /// <param name="count">Número máximo de leituras a devolver (por defeito: 50).</param>
        /// <response code="200">Lista de leituras mais recentes devolvida.</response>
        /// <response code="400">Valor de 'count' inválido.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="404">Ambiente não encontrado.</response>
        /// <response code="500">Erro interno ao obter as últimas leituras.</response>
        [HttpGet("environment/{environmentId:guid}/latest")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<SensorReading>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<SensorReading>>> GetLatestForEnvironment(
            Guid environmentId,
            [FromQuery] int count = 50)
        {
            if (count <= 0)
                return BadRequest("O parâmetro 'count' deve ser maior que zero.");

            try
            {
                var env = await _environmentRepository.GetByIdAsync(environmentId);
                if (env == null)
                    return NotFound($"Não existe nenhum ambiente com o ID {environmentId}.");

                var readings = await _repository.GetLatestForEnvironmentAsync(environmentId, count);
                return Ok(readings);
            }
            catch
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro ao obter as últimas leituras do ambiente. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region Create

        /// <summary>
        /// Regista uma nova leitura de sensores (endpoint típico para dispositivos IoT).
        /// </summary>
        /// <remarks>
        /// Este endpoint é pensado para ser chamado por um dispositivo IoT
        /// (por exemplo, um microcontrolador com sensores de temperatura e humidade).
        ///
        /// Exemplo de corpo de pedido:
        ///
        ///     POST /api/SensorReadings
        ///     {
        ///         "environmentId": "aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
        ///         "timestamp": "2025-12-11T18:30:00Z",
        ///         "temperature": 22.5,
        ///         "humidity": 45.3,
        ///         "light": 350.0
        ///     }
        ///
        /// Se o <c>timestamp</c> não for enviado, o servidor utiliza a data/hora atual.
        /// </remarks>
        /// <param name="reading">Dados da leitura de sensores.</param>
        /// <response code="201">Leitura registada com sucesso.</response>
        /// <response code="400">Dados inválidos.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="404">Ambiente associado não encontrado.</response>
        /// <response code="500">Erro interno ao registar a leitura.</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(SensorReading))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<SensorReading>> Create([FromBody] SensorReading reading)
        {
            if (!ModelState.IsValid)
                return BadRequest("Os dados enviados não são válidos. Verifique os campos obrigatórios.");

            try
            {
                var env = await _environmentRepository.GetByIdAsync(reading.EnvironmentId);
                if (env == null)
                    return NotFound($"Não existe nenhum ambiente com o ID {reading.EnvironmentId}.");

                var newId = await _repository.CreateAsync(reading);
                reading.ReadingId = newId;

                return CreatedAtAction(nameof(GetById), new { id = newId }, reading);
            }
            catch
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro ao registar a leitura de sensores. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region Update

        /// <summary>
        /// Atualiza uma leitura de sensores existente.
        /// </summary>
        /// <param name="id">ID da leitura a atualizar.</param>
        /// <param name="reading">Dados atualizados da leitura.</param>
        /// <response code="204">Leitura atualizada com sucesso.</response>
        /// <response code="400">ID do URL não corresponde ao ID do corpo, ou dados inválidos.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="404">Leitura ou ambiente associado não encontrados.</response>
        /// <response code="500">Erro interno ao atualizar a leitura.</response>
        [HttpPut("{id:long}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(long id, [FromBody] SensorReading reading)
        {
            if (id != reading.ReadingId)
                return BadRequest("O ID indicado no URL não coincide com o ID da leitura enviada no corpo do pedido.");

            if (!ModelState.IsValid)
                return BadRequest("Os dados enviados não são válidos. Verifique os campos obrigatórios.");

            try
            {
                var existing = await _repository.GetByIdAsync(id);
                if (existing == null)
                    return NotFound("Não foi encontrada nenhuma leitura com o ID indicado.");

                var env = await _environmentRepository.GetByIdAsync(reading.EnvironmentId);
                if (env == null)
                    return NotFound($"Não existe nenhum ambiente com o ID {reading.EnvironmentId}.");

                var success = await _repository.UpdateAsync(reading);
                if (!success)
                    return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "Ocorreu um erro ao atualizar a leitura de sensores. Tente novamente mais tarde."
                    );

                return NoContent();
            }
            catch
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro ao atualizar a leitura de sensores. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region Delete

        /// <summary>
        /// Remove uma leitura de sensores existente.
        /// </summary>
        /// <param name="id">ID da leitura a remover.</param>
        /// <response code="204">Leitura removida com sucesso.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="403">Token válido mas sem permissões (apenas ADMIN pode apagar leituras).</response>
        /// <response code="404">Leitura não encontrada.</response>
        /// <response code="500">Erro interno ao remover a leitura.</response>
        [HttpDelete("{id:long}")]
        [Authorize(Roles = "ADMIN")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                // Validar se existe (404)
                var existing = await _repository.GetByIdAsync(id);
                if (existing == null)
                {
                    return StatusCode(
                        StatusCodes.Status404NotFound,
                        $"Não foi encontrada nenhuma leitura com o ID {id}."
                    );
                }

                // Tentar apagar
                var success = await _repository.DeleteAsync(id);

                // Validar sucesso da operação (500 Lógico)
                if (!success)
                {
                    return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "Ocorreu um erro ao tentar apagar a leitura de sensores da base de dados."
                    );
                }

                return NoContent();
            }
            catch
            {
                // Capturar Exceção (500 Crítico)
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro interno inesperado ao apagar a leitura de sensores."
                );
            }
        }

        #endregion
    }
}