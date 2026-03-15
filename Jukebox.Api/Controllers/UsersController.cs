using Jukebox.Api.Models.Entities;
using Jukebox.Api.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jukebox.Api.Controllers
{
    /// <summary>
    /// Endpoints para gestão de utilizadores da aplicação Jukebox.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _repository;

        #region Constructor

        public UsersController(IUserRepository repository)
        {
            _repository = repository;
        }

        #endregion

        #region GetAll

        /// <summary>
        /// Obtém a lista de todos os utilizadores.
        /// </summary>
        /// <remarks>
        /// Exemplo de pedido:
        ///
        ///     GET /api/Users
        ///
        /// Devolve todos os utilizadores registados na base de dados.
        /// </remarks>
        /// <response code="200">Lista de utilizadores devolvida com sucesso.</response>
        /// <response code="401">Não autenticado.</response>
        /// <response code="403">Sem permissões (apenas ADMIN).</response>
        /// <response code="500">Erro interno ao obter a lista de utilizadores.</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<User>))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<User>>> GetAll()
        {
            if (!User.IsInRole("ADMIN"))
            {
                return StatusCode(StatusCodes.Status403Forbidden, "Não tem permissões para listar utilizadores.");
            }

            try
            {
                var list = await _repository.GetAllAsync();
                return Ok(list);
            }
            catch
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro ao obter a lista de utilizadores. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region GetById

        /// <summary>
        /// Obtém um utilizador específico pelo seu ID.
        /// </summary>
        /// <param name="id">ID do utilizador.</param>
        /// <response code="200">Utilizador encontrado.</response>
        /// <response code="401">Não autenticado.</response>
        /// <response code="403">Sem permissões (apenas ADMIN).</response>
        /// <response code="404">Não foi encontrado utilizador com o ID indicado.</response>
        /// <response code="500">Erro interno ao obter o utilizador.</response>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(User))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<User>> GetById(Guid id)
        {
            if (!User.IsInRole("ADMIN"))
            {
                return StatusCode(StatusCodes.Status403Forbidden, "Não tem permissões para consultar utilizadores.");
            }

            try
            {
                var user = await _repository.GetByIdAsync(id);
                if (user == null)
                    return NotFound($"Não foi encontrado nenhum utilizador com o ID {id}.");

                return Ok(user);
            }
            catch
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro ao obter o utilizador. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region GetByEmail

        /// <summary>
        /// Obtém um utilizador pelo seu endereço de email.
        /// </summary>
        /// <param name="email">Endereço de email do utilizador.</param>
        /// <response code="200">Utilizador encontrado.</response>
        /// <response code="401">Não autenticado.</response>
        /// <response code="403">Sem permissões (apenas ADMIN).</response>
        /// <response code="404">Não foi encontrado utilizador com o email indicado.</response>
        /// <response code="500">Erro interno ao obter o utilizador.</response>
        [HttpGet("email")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(User))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<User>> GetByEmail([FromQuery] string email)
        {
            if (!User.IsInRole("ADMIN"))
            {
                return StatusCode(StatusCodes.Status403Forbidden, "Não tem permissões para consultar utilizadores.");
            }

            if (string.IsNullOrWhiteSpace(email))
                return BadRequest("O email é obrigatório.");

            try
            {
                var user = await _repository.GetByEmailAsync(email);
                if (user == null)
                    return NotFound($"Não foi encontrado nenhum utilizador com o email '{email}'.");

                return Ok(user);
            }
            catch
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro ao obter o utilizador pelo email. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region Create

        /// <summary>
        /// Cria um novo utilizador.
        /// </summary>
        /// <remarks>
        /// Exemplo de corpo de pedido:
        ///
        ///     POST /api/Users
        ///     {
        ///         "name": "João Silva",
        ///         "email": "joao.silva@example.com",
        ///         "passwordHash": "hash_da_password",
        ///         "role": "USER"
        ///     }
        ///
        /// O campo <c>UserId</c> pode ser omitido ou definido como GUID vazio;
        /// será gerado automaticamente pelo servidor.
        /// </remarks>
        /// <param name="user">Dados do utilizador a criar.</param>
        /// <response code="201">Utilizador criado com sucesso.</response>
        /// <response code="400">Dados inválidos.</response>
        /// <response code="401">Não autenticado.</response>
        /// <response code="403">Sem permissões (apenas ADMIN).</response>
        /// <response code="500">Erro interno ao criar o utilizador.</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(User))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<User>> Create([FromBody] User user)
        {
            if (!User.IsInRole("ADMIN"))
            {
                return StatusCode(StatusCodes.Status403Forbidden, "Não tem permissões para criar utilizadores.");
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var newId = await _repository.CreateAsync(user);
                user.UserId = newId;

                return CreatedAtAction(nameof(GetById), new { id = newId }, user);
            }
            catch
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro ao criar o utilizador. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region Update

        /// <summary>
        /// Atualiza os dados de um utilizador existente.
        /// </summary>
        /// <param name="id">ID do utilizador a atualizar.</param>
        /// <param name="user">Dados atualizados do utilizador.</param>
        /// <response code="204">Utilizador atualizado com sucesso.</response>
        /// <response code="400">ID do URL não corresponde ao ID do corpo, ou dados inválidos.</response>
        /// <response code="401">Não autenticado.</response>
        /// <response code="403">Sem permissões (apenas ADMIN).</response>
        /// <response code="404">Utilizador não encontrado.</response>
        /// <response code="500">Erro interno ao atualizar o utilizador.</response>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(Guid id, [FromBody] User user)
        {
            if (!User.IsInRole("ADMIN"))
            {
                return StatusCode(StatusCodes.Status403Forbidden, "Não tem permissões para atualizar utilizadores.");
            }

            if (id != user.UserId)
                return BadRequest("ID do URL não coincide com o corpo do pedido.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var exists = await _repository.GetByIdAsync(id);
                if (exists == null)
                    return NotFound($"Não foi encontrado nenhum utilizador com o ID {id}.");

                var success = await _repository.UpdateAsync(user);
                if (!success)
                    return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "Ocorreu um erro ao atualizar o utilizador. Tente novamente mais tarde."
                    );

                return NoContent();
            }
            catch
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro ao atualizar o utilizador. Tente novamente mais tarde."
                );
            }
        }

        #endregion

        #region Delete

        /// <summary>
        /// Remove um utilizador existente.
        /// </summary>
        /// <param name="id">ID do utilizador a remover.</param>
        /// <response code="204">Utilizador removido com sucesso.</response>
        /// <response code="401">Não autenticado.</response>
        /// <response code="403">Sem permissões (apenas ADMIN).</response>
        /// <response code="404">Utilizador não encontrado.</response>
        /// <response code="500">Erro interno ao remover o utilizador.</response>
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
                        $"Não foi encontrado nenhum utilizador com o ID {id}."
                    );
                }

                // Tentar apagar
                var success = await _repository.DeleteAsync(id);

                // Validar sucesso da operação (500 Lógico)
                if (!success)
                {
                    return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "Ocorreu um erro ao tentar apagar o utilizador da base de dados. Tente novamente mais tarde."
                    );
                }

                return NoContent();
            }
            catch
            {
                // Capturar Exceção (500 Crítico)
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro interno inesperado ao apagar o utilizador. Tente novamente mais tarde."
                );
            }
        }

        #endregion
    }
}