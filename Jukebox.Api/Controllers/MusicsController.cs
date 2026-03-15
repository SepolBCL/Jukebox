using Jukebox.Api.Models.Entities;
using Jukebox.Api.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jukebox.Api.Controllers
{
    /// <summary>
    /// Endpoints para gestão de músicas na aplicação Jukebox.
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
    [Authorize]
    public class MusicsController : ControllerBase
    {
        private readonly IMusicRepository _repository;
        private readonly IMusicExternalMetadataRepository _metadataRepository;

        #region Constructor

        public MusicsController(
            IMusicRepository repository,
            IMusicExternalMetadataRepository metadataRepository)
        {
            _repository = repository;
            _metadataRepository = metadataRepository;
        }

        #endregion

        #region GetAll

        /// <summary>
        /// Obtém a lista de todas as músicas.
        /// </summary>
        /// <remarks>
        /// Exemplo de pedido:
        ///
        ///     GET /api/Musics
        ///
        /// Devolve todas as músicas registadas na base de dados, sem filtros.
        /// </remarks>
        /// <response code="200">Lista de músicas devolvida com sucesso.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="500">Erro interno ao obter a lista de músicas.</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<Music>))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<Music>>> GetAll()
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
                    "Ocorreu um erro ao obter a lista de músicas. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region GetById

        /// <summary>
        /// Obtém uma música específica pelo seu ID.
        /// </summary>
        /// <param name="id">ID da música.</param>
        /// <response code="200">Música encontrada.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="404">Não foi encontrada música com o ID indicado.</response>
        /// <response code="500">Erro interno ao obter a música.</response>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Music))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Music>> GetById(Guid id)
        {
            try
            {
                var music = await _repository.GetByIdAsync(id);
                if (music == null)
                    return NotFound($"Não foi encontrada nenhuma música com o ID {id}.");

                return Ok(music);
            }
            catch
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro ao obter a música. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region GetByArtist

        /// <summary>
        /// Obtém todas as músicas de um determinado artista.
        /// </summary>
        /// <param name="artistName">Nome do artista.</param>
        /// <response code="200">Lista de músicas do artista devolvida.</response>
        /// <response code="400">Parâmetro 'artistName' inválido ou vazio.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="500">Erro interno ao obter músicas por artista.</response>
        [HttpGet("artist/{artistName}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<Music>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<Music>>> GetByArtist(string artistName)
        {
            if (string.IsNullOrWhiteSpace(artistName))
                return BadRequest("O parâmetro 'artistName' é obrigatório.");

            try
            {
                var list = await _repository.GetByArtistAsync(artistName);
                return Ok(list);
            }
            catch
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro ao obter as músicas do artista. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region SearchByTitle

        /// <summary>
        /// Pesquisa músicas pelo título (match parcial).
        /// </summary>
        /// <param name="title">Texto a pesquisar no título.</param>
        /// <response code="200">Lista de músicas que correspondem ao critério.</response>
        /// <response code="400">Quando o parâmetro de pesquisa não é fornecido.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="500">Erro interno ao pesquisar músicas.</response>
        [HttpGet("search")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<Music>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<Music>>> SearchByTitle([FromQuery] string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return BadRequest("O parâmetro 'title' é obrigatório.");

            try
            {
                var list = await _repository.SearchByTitleAsync(title);
                return Ok(list);
            }
            catch
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro ao pesquisar músicas. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region Create

        /// <summary>
        /// Cria uma nova música.
        /// </summary>
        /// <remarks>
        /// Exemplo de corpo de pedido:
        ///
        ///     POST /api/Musics
        ///     {
        ///         "title": "Everlong",
        ///         "artist": "Foo Fighters",
        ///         "album": "The Colour and the Shape",
        ///         "audioUrl": "https://example.com/everlong.mp3",
        ///         "releaseDate": "1997-05-20"
        ///     }
        ///
        /// O campo <c>MusicId</c> pode ser omitido ou definido como GUID vazio; será gerado automaticamente.
        /// </remarks>
        /// <param name="music">Dados da música a criar.</param>
        /// <response code="201">Música criada com sucesso.</response>
        /// <response code="400">Dados inválidos.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="500">Erro interno ao criar a música.</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(Music))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Music>> Create([FromBody] Music music)
        {
            if (!ModelState.IsValid)
                return BadRequest("Os dados enviados não são válidos. Verifique os campos obrigatórios.");

            try
            {
                var newId = await _repository.CreateAsync(music);
                music.MusicId = newId;

                return CreatedAtAction(nameof(GetById), new { id = newId }, music);
            }
            catch
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro ao criar a música. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region Update

        /// <summary>
        /// Atualiza os dados de uma música existente.
        /// </summary>
        /// <param name="id">ID da música a atualizar.</param>
        /// <param name="music">Dados atualizados da música.</param>
        /// <response code="204">Música atualizada com sucesso.</response>
        /// <response code="400">ID do URL não corresponde ao ID do corpo, ou dados inválidos.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="404">Música não encontrada.</response>
        /// <response code="500">Erro interno ao atualizar a música.</response>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(Guid id, [FromBody] Music music)
        {
            if (id != music.MusicId)
                return BadRequest("O ID indicado no URL não coincide com o ID da música enviada no corpo do pedido.");

            if (!ModelState.IsValid)
                return BadRequest("Os dados enviados não são válidos. Verifique os campos obrigatórios.");

            try
            {
                var exists = await _repository.GetByIdAsync(id);
                if (exists == null)
                    return NotFound($"Não foi encontrada nenhuma música com o ID {id}.");

                var success = await _repository.UpdateAsync(music);
                if (!success)
                    return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "Ocorreu um erro ao atualizar a música. Tente novamente mais tarde."
                    );

                return NoContent();
            }
            catch
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro ao atualizar a música. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region Delete

        /// <summary>
        /// Remove uma música existente.
        /// </summary>
        /// <param name="id">ID da música a remover.</param>
        /// <response code="204">Música removida com sucesso.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="403">Token válido mas sem permissões (apenas ADMIN pode apagar músicas).</response>
        /// <response code="404">Música não encontrada.</response>
        /// <response code="500">Erro interno ao remover a música.</response>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(Guid id)
        {
            // 1. Validar Permissões (403) manualmente para enviar mensagem personalizada
            if (!User.IsInRole("ADMIN"))
            {
                return StatusCode(
                    StatusCodes.Status403Forbidden,
                    "Não tem permissões para realizar esta operação."
                );
            }

            try
            {
                // 2. Validar se existe (404)
                var exists = await _repository.GetByIdAsync(id);
                if (exists == null)
                {
                    // Usamos StatusCode 404 com corpo de texto explicitamente
                    return StatusCode(
                        StatusCodes.Status404NotFound,
                        $"Não foi encontrada nenhuma música com o ID {id}."
                    );
                }

                // 3. Tentar apagar
                var success = await _repository.DeleteAsync(id);

                // 4. Validar sucesso da operação (500 Lógico)
                if (!success)
                {
                    return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "Ocorreu um erro ao tentar apagar a música da base de dados."
                    );
                }

                return NoContent();
            }
            catch
            {
                // 5. Capturar Exceção (500 Crítico)
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro interno inesperado ao apagar a música."
                );
            }
        }

        #endregion

        #region GetExternalMetadata

        /// <summary>
        /// Obtém os metadados externos de uma música a partir de serviços de terceiros.
        /// </summary>
        /// <remarks>
        /// Estes metadados são tipicamente preenchidos com base em serviços externos,
        /// como Spotify ou LastFM, e armazenados na tabela <c>MusicExternalMetadata</c>.
        ///
        /// Exemplo de pedido:
        ///
        ///     GET /api/Musics/{id}/external-metadata
        ///
        /// Exemplo de resposta:
        ///
        ///     {
        ///         "musicId": "aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
        ///         "externalId": "5W3cjX2J3tjhG8zb6u0qHn",
        ///         "provider": "Spotify",
        ///         "genre": "Alternative Rock",
        ///         "imageUrl": "https://i.scdn.co/image/...",
        ///         "previewUrl": "https://p.scdn.co/mp3-preview/..."
        ///     }
        ///
        /// Se não existirem metadados externos para a música, é devolvido 404.
        /// </remarks>
        /// <param name="id">ID da música interna.</param>
        /// <response code="200">Metadados externos encontrados e devolvidos.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="404">Música não encontrada ou sem metadados externos associados.</response>
        /// <response code="500">Erro interno ao obter os metadados externos.</response>
        [HttpGet("{id:guid}/external-metadata")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(MusicExternalMetadata))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<MusicExternalMetadata>> GetExternalMetadata(Guid id)
        {
            try
            {
                // Verifica se a música existe
                var music = await _repository.GetByIdAsync(id);
                if (music == null)
                    return NotFound($"Não existe nenhuma música com o ID {id}.");

                // Tenta obter os metadados externos
                var metadata = await _metadataRepository.GetByMusicIdAsync(id);
                if (metadata == null)
                    return NotFound("Não existem metadados externos registados para esta música.");

                return Ok(metadata);
            }
            catch
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro ao obter os metadados externos da música. Tente novamente mais tarde."
                );
            }
        }

        #endregion
    }
}