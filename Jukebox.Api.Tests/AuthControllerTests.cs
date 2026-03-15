using System.Security.Claims;
using Jukebox.Api.Controllers;
using Jukebox.Api.Models.DTOs.Auth;
using Jukebox.Api.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace Jukebox.Api.Tests.Controllers
{
    public class AuthControllerTests
    {
        private readonly Mock<IAuthService> _authServiceMock;
        private readonly Mock<IPasswordResetService> _passwordResetServiceMock;
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            _authServiceMock = new Mock<IAuthService>();
            _passwordResetServiceMock = new Mock<IPasswordResetService>();

            _controller = new AuthController(
                _authServiceMock.Object,
                _passwordResetServiceMock.Object);
        }

        #region Login

        [Fact]
        public async Task Login_InvalidModel_ReturnsBadRequest()
        {
            // Arrange
            var request = new LoginRequest
            {
                Email = "",
                Password = ""
            };

            _controller.ModelState.AddModelError("Email", "Required");

            // Act
            var result = await _controller.Login(request);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.IsType<SerializableError>(badRequest.Value);
        }

        [Fact]
        public async Task Login_InvalidCredentials_ReturnsUnauthorized()
        {
            // Arrange
            var request = new LoginRequest
            {
                Email = "user@test.com",
                Password = "wrongpassword"
            };

            _authServiceMock
                .Setup(s => s.AuthenticateAsync(request.Email, request.Password))
                .ReturnsAsync((LoginResponse?)null);

            // Act
            var result = await _controller.Login(request);

            // Assert
            var unauthorized = Assert.IsType<UnauthorizedObjectResult>(result.Result);
            Assert.Equal("Credenciais inválidas.", unauthorized.Value);
        }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsOkWithToken()
        {
            // Arrange
            var request = new LoginRequest
            {
                Email = "user@test.com",
                Password = "password123"
            };

            var loginResponse = new LoginResponse
            {
                Token = "fake-jwt-token",
                ExpiresAtUtc = DateTime.UtcNow.AddMinutes(60),
                Email = request.Email,
                Role = "ADMIN"
            };

            _authServiceMock
                .Setup(s => s.AuthenticateAsync(request.Email, request.Password))
                .ReturnsAsync(loginResponse);

            // Act
            var result = await _controller.Login(request);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsType<LoginResponse>(ok.Value);

            Assert.Equal(loginResponse.Token, value.Token);
            Assert.Equal(loginResponse.Email, value.Email);
            Assert.Equal(loginResponse.Role, value.Role);
        }

        #endregion

        #region ForgotPassword

        [Fact]
        public async Task ForgotPassword_InvalidEmail_ReturnsBadRequest()
        {
            // Arrange
            var request = new ForgotPasswordRequest
            {
                Email = ""
            };

            // Act
            var result = await _controller.ForgotPassword(request);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("O email é obrigatório.", badRequest.Value);
        }

        [Fact]
        public async Task ForgotPassword_ValidEmail_ReturnsOk_AndCallsService()
        {
            // Arrange
            var request = new ForgotPasswordRequest
            {
                Email = "user@test.com"
            };

            _passwordResetServiceMock
                .Setup(s => s.RequestPasswordResetAsync(request.Email))
                .Returns(Task.CompletedTask)
                .Verifiable();

            // Act
            var result = await _controller.ForgotPassword(request);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Se o email existir, foi enviado um link de recuperação de password.", ok.Value);

            _passwordResetServiceMock.Verify(
                s => s.RequestPasswordResetAsync(request.Email),
                Times.Once);
        }

        #endregion

        #region ResetPassword

        [Fact]
        public async Task ResetPassword_InvalidRequest_ReturnsBadRequest()
        {
            // Arrange
            var request = new ResetPasswordRequest
            {
                Token = "",
                NewPassword = ""
            };

            // Act
            var result = await _controller.ResetPassword(request);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Token e nova password são obrigatórios.", badRequest.Value);
        }

        [Fact]
        public async Task ResetPassword_TokenInvalidOrExpired_ReturnsNotFound()
        {
            // Arrange
            var request = new ResetPasswordRequest
            {
                Token = "invalid-token",
                NewPassword = "NovaPassword123!"
            };

            _passwordResetServiceMock
                .Setup(s => s.ResetPasswordAsync(request.Token, request.NewPassword))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.ResetPassword(request);

            // Assert
            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Token inválido, expirado ou utilizador não encontrado.", notFound.Value);
        }

        [Fact]
        public async Task ResetPassword_ValidToken_ReturnsOk()
        {
            // Arrange
            var request = new ResetPasswordRequest
            {
                Token = "valid-token",
                NewPassword = "NovaPassword123!"
            };

            _passwordResetServiceMock
                .Setup(s => s.ResetPasswordAsync(request.Token, request.NewPassword))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.ResetPassword(request);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Password alterada com sucesso.", ok.Value);
        }

        #endregion
    }
}
