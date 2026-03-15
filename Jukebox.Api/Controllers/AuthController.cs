using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Jukebox.Api.Models.DTOs.Auth;
using Jukebox.Api.Services.Interfaces;

namespace Jukebox.Api.Controllers
{
    /// <summary>
    /// Endpoints relacionados com autenticação e emissão de tokens JWT.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IPasswordResetService _passwordResetService;

        #region Constructor

        public AuthController(IAuthService authService, IPasswordResetService passwordResetService)
        {
            _authService = authService;
            _passwordResetService = passwordResetService;
        }

        #endregion

        #region Login

        /// <summary>
        /// Autentica um utilizador e devolve um token JWT.
        /// </summary>
        /// <remarks>
        /// Exemplo de pedido:
        ///
        ///     POST /api/Auth/login
        ///     {
        ///         "email": "admin@example.com",
        ///         "password": "admin123"
        ///     }
        ///
        /// Se as credenciais forem válidas, é devolvido um token JWT.
        /// </remarks>
        /// <param name="request">Dados de login (email e password).</param>
        /// <response code="200">Autenticação bem sucedida, token devolvido.</response>
        /// <response code="400">Pedido inválido.</response>
        /// <response code="401">Credenciais inválidas.</response>
        /// <response code="500">Erro interno no servidor.</response>
        [HttpPost("login")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoginResponse))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var result = await _authService.AuthenticateAsync(request.Email, request.Password);
                if (result == null)
                    return Unauthorized("Credenciais inválidas.");

                return Ok(result);
            }
            catch
            {
                return StatusCode(500, "Ocorreu um erro ao tentar realizar o login. Tente novamente mais tarde.");
            }
        }

        #endregion

        #region Me

        /// <summary>
        /// Devolve informação básica sobre o utilizador autenticado.
        /// </summary>
        /// <response code="200">Informação do utilizador autenticado.</response>
        /// <response code="401">Quando não é enviado um token válido.</response>
        [HttpGet("me")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<object> Me()
        {
            return Ok(new
            {
                // Tenta obter 'sub' ou o NameIdentifier (mapeamento do .NET)
                userId = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value
                 ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,

                name = User.Identity?.Name,

                email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value,

                role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value
            });
        }

        #endregion

        #region ForgotPassword

        /// <summary>
        /// Inicia o processo de recuperação de password.
        /// </summary>
        /// <response code="200">Pedido recebido.</response>
        /// <response code="400">Pedido inválido.</response>
        /// <response code="500">Erro interno no servidor.</response>
        [HttpPost("forgot-password")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            try
            {
                if (!ModelState.IsValid || string.IsNullOrWhiteSpace(request.Email))
                    return BadRequest("O email é obrigatório.");

                await _passwordResetService.RequestPasswordResetAsync(request.Email);

                return Ok("Se o email existir, foi enviado um link de recuperação de password.");
            }
            catch
            {
                return StatusCode(500, "Ocorreu um erro ao processar o pedido de recuperação. Tente novamente.");
            }
        }

        #endregion

        #region ResetPassword

        /// <summary>
        /// Conclui o processo de recuperação de password.
        /// </summary>
        /// <response code="200">Password alterada com sucesso.</response>
        /// <response code="400">Pedido inválido.</response>
        /// <response code="404">Token inválido ou expirado.</response>
        /// <response code="500">Erro interno no servidor.</response>
        [HttpPost("reset-password")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            try
            {
                if (!ModelState.IsValid ||
                    string.IsNullOrWhiteSpace(request.Token) ||
                    string.IsNullOrWhiteSpace(request.NewPassword))
                {
                    return BadRequest("Token e nova password são obrigatórios.");
                }

                var success = await _passwordResetService.ResetPasswordAsync(request.Token, request.NewPassword);
                if (!success)
                    return NotFound("Token inválido, expirado ou utilizador não encontrado.");

                return Ok("Password alterada com sucesso.");
            }
            catch
            {
                return StatusCode(500, "Ocorreu um erro ao redefinir a password. Tente novamente.");
            }
        }

        #endregion
    }
}