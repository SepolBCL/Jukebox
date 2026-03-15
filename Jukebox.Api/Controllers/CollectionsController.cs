using Jukebox.Api.Models.Entities;
using Jukebox.Api.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jukebox.Api.Controllers
{
    /// <summary>
    /// Endpoints para gerir coleções de músicas dos utilizadores.
    /// </summary>
    /// <remarks>
    /// Todos os endpoints deste controlador requerem autenticação JWT.
    /// Se o cliente não enviar um token válido no cabeçalho
    /// <c>Authorization: Bearer &lt;token&gt;</c>, a API devolve:
    ///
    /// * <c>401 Unauthorized</c> – quando não há token ou é inválido;
    /// * <c>403 Forbidden</c> – quando o token é válido mas o utilizador
    ///   não tem permissões suficientes (por exemplo, não é ADMIN).
    /// </remarks>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CollectionsController : ControllerBase
    {
        private readonly ICollectionRepository _repository;
        private readonly IMusicRepository _musicRepository;
        private readonly ICollectionMusicRepository _collectionMusicRepository;

        #region Constructor

        public CollectionsController(
            ICollectionRepository repository,
            IMusicRepository musicRepository,
            ICollectionMusicRepository collectionMusicRepository)
        {
            _repository = repository;
            _musicRepository = musicRepository;
            _collectionMusicRepository = collectionMusicRepository;
        }

        #endregion

        #region GetAll

        /// <summary>
        /// Obtém a lista de todas as coleções existentes.
        /// </summary>
        /// <remarks>
        /// Exemplo de pedido:
        ///
        ///     GET /api/Collections
        ///
        /// Este endpoint devolve todas as coleções, independentemente do utilizador.
        /// </remarks>
        /// <response code="200">Lista de coleções devolvida com sucesso.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<MusicCollection>))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<MusicCollection>>> GetAll()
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
                    "Ocorreu um erro ao obter a lista de coleções. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region GetById

        /// <summary>
        /// Obtém uma coleção específica pelo seu ID.
        /// </summary>
        /// <param name="id">ID da coleção.</param>
        /// <response code="200">Coleção encontrada.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="404">Não foi encontrada coleção com o ID indicado.</response>
        /// <response code="500">Erro interno ao obter a coleção.</response>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(MusicCollection))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<MusicCollection>> GetById(Guid id)
        {
            try
            {
                var collection = await _repository.GetByIdAsync(id);
                if (collection == null)
                    return NotFound($"Não foi encontrada nenhuma coleção com o ID {id}.");

                return Ok(collection);
            }
            catch
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro ao obter a coleção. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region GetByOwner

        /// <summary>
        /// Obtém todas as coleções de um determinado utilizador (owner).
        /// </summary>
        /// <param name="ownerId">ID do utilizador proprietário.</param>
        /// <response code="200">Lista de coleções do utilizador devolvida.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="500">Erro interno ao obter as coleções.</response>
        [HttpGet("owner/{ownerId:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<MusicCollection>))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<MusicCollection>>> GetByOwner(Guid ownerId)
        {
            try
            {
                var list = await _repository.GetByOwnerAsync(ownerId);
                return Ok(list);
            }
            catch
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro ao obter as coleções do utilizador. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region SearchByTitle

        /// <summary>
        /// Pesquisa coleções pelo título (match parcial).
        /// </summary>
        /// <param name="title">Texto a pesquisar no título da coleção.</param>
        /// <response code="200">Lista de coleções que correspondem ao critério.</response>
        /// <response code="400">Quando o parâmetro de pesquisa é inválido ou vazio.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="500">Erro interno ao pesquisar coleções.</response>
        [HttpGet("search")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<MusicCollection>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<MusicCollection>>> SearchByTitle([FromQuery] string title)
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
                    "Ocorreu um erro ao pesquisar coleções. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region Create

        /// <summary>
        /// Cria uma nova coleção de músicas.
        /// </summary>
        /// <remarks>
        /// Exemplo de corpo de pedido:
        ///
        ///     POST /api/Collections
        ///     {
        ///         "title": "Playlist Chill",
        ///         "style": "Chill",
        ///         "ownerId": "aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee"
        ///     }
        ///
        /// O campo <c>CollectionId</c> pode ser omitido ou definido como GUID vazio;
        /// será gerado automaticamente pelo servidor.
        /// </remarks>
        /// <param name="collection">Dados da coleção a criar.</param>
        /// <response code="201">Coleção criada com sucesso.</response>
        /// <response code="400">Dados inválidos.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="500">Erro interno ao criar a coleção.</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(MusicCollection))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<MusicCollection>> Create([FromBody] MusicCollection collection)
        {
            if (!ModelState.IsValid)
                return BadRequest("Os dados enviados não são válidos. Verifique os campos obrigatórios.");

            try
            {
                var newId = await _repository.CreateAsync(collection);
                collection.CollectionId = newId;

                return CreatedAtAction(nameof(GetById), new { id = newId }, collection);
            }
            catch
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro ao criar a coleção. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region Update

        /// <summary>
        /// Atualiza uma coleção existente.
        /// </summary>
        /// <param name="id">ID da coleção a atualizar.</param>
        /// <param name="collection">Dados atualizados da coleção.</param>
        /// <response code="204">Coleção atualizada com sucesso.</response>
        /// <response code="400">ID do URL não corresponde ao ID do corpo, ou dados inválidos.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="404">Coleção não encontrada.</response>
        /// <response code="500">Erro interno ao atualizar a coleção.</response>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(Guid id, [FromBody] MusicCollection collection)
        {
            if (id != collection.CollectionId)
                return BadRequest("O ID indicado no URL não coincide com o ID da coleção enviada no corpo do pedido.");

            if (!ModelState.IsValid)
                return BadRequest("Os dados enviados não são válidos. Verifique os campos obrigatórios.");

            try
            {
                var exists = await _repository.GetByIdAsync(id);
                if (exists == null)
                    return NotFound($"Não foi encontrada nenhuma coleção com o ID {id}.");

                var success = await _repository.UpdateAsync(collection);
                if (!success)
                    return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "Ocorreu um erro ao atualizar a coleção. Tente novamente mais tarde."
                    );

                return NoContent();
            }
            catch
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro ao atualizar a coleção. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region Delete

        /// <summary>
        /// Remove uma coleção existente.
        /// </summary>
        /// <param name="id">ID da coleção a remover.</param>
        /// <response code="204">Coleção removida com sucesso.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="403">Token válido mas sem permissões (apenas ADMIN pode apagar coleções).</response>
        /// <response code="404">Coleção não encontrada.</response>
        /// <response code="500">Erro interno ao remover a coleção.</response>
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
                    return StatusCode(
                        StatusCodes.Status404NotFound,
                        $"Não foi encontrada nenhuma coleção com o ID {id}."
                    );
                }

                // 3. Tentar apagar
                var success = await _repository.DeleteAsync(id);

                // 4. Validar sucesso da operação (500 Lógico)
                if (!success)
                {
                    return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "Erro ao apagar coleção da base de dados."
                    );
                }

                return NoContent();
            }
            catch
            {
                // 5. Capturar Exceção (500 Crítico)
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Erro interno inesperado ao apagar a coleção."
                );
            }
        }

        #endregion

        #region GetMusicsForCollection

        /// <summary>
        /// Obtém todas as músicas associadas a uma coleção.
        /// </summary>
        /// <param name="collectionId">ID da coleção.</param>
        /// <response code="200">Lista de músicas da coleção devolvida.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="404">Coleção não encontrada.</response>
        /// <response code="500">Erro interno ao obter as músicas da coleção.</response>
        [HttpGet("{collectionId:guid}/musics")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<Music>))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<Music>>> GetMusicsForCollection(Guid collectionId)
        {
            try
            {
                var collection = await _repository.GetByIdAsync(collectionId);
                if (collection == null)
                    return NotFound($"Não existe nenhuma coleção com o ID {collectionId}.");

                var musics = await _collectionMusicRepository.GetMusicsForCollectionAsync(collectionId);
                return Ok(musics);
            }
            catch
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro ao obter as músicas da coleção. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region AddMusicToCollection

        /// <summary>
        /// Adiciona uma música a uma coleção.
        /// </summary>
        /// <remarks>
        /// Exemplo de pedido:
        ///
        ///     POST /api/Collections/{collectionId}/musics/{musicId}
        ///
        /// Esta operação associa uma música já existente a uma coleção existente.
        /// </remarks>
        /// <param name="collectionId">ID da coleção.</param>
        /// <param name="musicId">ID da música.</param>
        /// <response code="201">Associação criada com sucesso.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="404">Coleção ou música não encontrada.</response>
        /// <response code="409">A música já se encontra associada à coleção.</response>
        /// <response code="500">Erro interno ao criar a associação.</response>
        [HttpPost("{collectionId:guid}/musics/{musicId:guid}")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddMusicToCollection(Guid collectionId, Guid musicId)
        {
            try
            {
                var collection = await _repository.GetByIdAsync(collectionId);
                if (collection == null)
                    return NotFound($"Não existe nenhuma coleção com o ID {collectionId}.");

                var music = await _musicRepository.GetByIdAsync(musicId);
                if (music == null)
                    return NotFound($"Não existe nenhuma música com o ID {musicId}.");

                var alreadyExists = await _collectionMusicRepository.ExistsAsync(collectionId, musicId);
                if (alreadyExists)
                    return Conflict("A música já está associada a esta coleção.");

                var success = await _collectionMusicRepository.AddMusicToCollectionAsync(collectionId, musicId);

                if (!success)
                    return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "Ocorreu um erro ao associar a música à coleção. Tente novamente mais tarde."
                    );

                return CreatedAtAction(
                    nameof(GetMusicsForCollection),
                    new { collectionId },
                    null
                );
            }
            catch
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro ao associar a música à coleção. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region RemoveMusicFromCollection

        /// <summary>
        /// Remove uma música de uma coleção.
        /// </summary>
        /// <remarks>
        /// Exemplo de pedido:
        ///
        ///     DELETE /api/Collections/{collectionId}/musics/{musicId}
        ///
        /// Esta operação remove a associação entre a música e a coleção,
        /// mas não apaga a música nem a coleção da base de dados.
        /// </remarks>
        /// <param name="collectionId">ID da coleção.</param>
        /// <param name="musicId">ID da música.</param>
        /// <response code="200">Associação removida com sucesso.</response>
        /// <response code="401">Não autenticado. Envie um token JWT válido.</response>
        /// <response code="404">Coleção, música ou associação não encontrada.</response>
        /// <response code="500">Erro interno ao remover a associação.</response>
        [HttpDelete("{collectionId:guid}/musics/{musicId:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RemoveMusicFromCollection(Guid collectionId, Guid musicId)
        {
            try
            {
                var collection = await _repository.GetByIdAsync(collectionId);
                if (collection == null)
                    return NotFound($"Não existe nenhuma coleção com o ID {collectionId}.");

                var music = await _musicRepository.GetByIdAsync(musicId);
                if (music == null)
                    return NotFound($"Não existe nenhuma música com o ID {musicId}.");

                var exists = await _collectionMusicRepository.ExistsAsync(collectionId, musicId);
                if (!exists)
                    return NotFound("A música não está associada a esta coleção.");

                var success = await _collectionMusicRepository.RemoveMusicFromCollectionAsync(collectionId, musicId);
                if (!success)
                    return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "Ocorreu um erro ao remover a música da coleção no servidor."
                    );
                return Ok("Música removida da coleção com sucesso.");
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Erro inesperado: " + ex.Message
                );
            }
        }

        #endregion
    }
}