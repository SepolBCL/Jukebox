using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Jukebox.Api.Controllers;
using Jukebox.Api.Models.Entities;
using Jukebox.Api.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace Jukebox.Api.Tests.Controllers
{
    public class UsersControllerTests
    {
        private readonly Mock<IUserRepository> _userRepoMock;
        private readonly UsersController _controller;

        public UsersControllerTests()
        {
            _userRepoMock = new Mock<IUserRepository>();
            _controller = new UsersController(_userRepoMock.Object);
        }

        #region GetAll

        [Fact]
        public async Task GetAll_ReturnsOk_WithList()
        {
            // Arrange
            var users = new List<User>
            {
                new User { UserId = Guid.NewGuid(), Name = "User 1", Email = "u1@test.com" },
                new User { UserId = Guid.NewGuid(), Name = "User 2", Email = "u2@test.com" }
            };

            _userRepoMock
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(users);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsAssignableFrom<IEnumerable<User>>(ok.Value);
            Assert.Equal(2, value.Count());
        }

        #endregion

        #region GetById

        [Fact]
        public async Task GetById_ExistingUser_ReturnsOk()
        {
            // Arrange
            var id = Guid.NewGuid();
            var user = new User
            {
                UserId = id,
                Name = "User Test",
                Email = "user@test.com"
            };

            _userRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(user);

            // Act
            var result = await _controller.GetById(id);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsType<User>(ok.Value);
            Assert.Equal(id, value.UserId);
        }

        [Fact]
        public async Task GetById_NotFound_Returns404()
        {
            // Arrange
            var id = Guid.NewGuid();

            _userRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((User?)null);

            // Act
            var result = await _controller.GetById(id);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        #endregion

        #region GetByEmail

        [Fact]
        public async Task GetByEmail_Existing_ReturnsOk()
        {
            // Arrange
            var email = "user@test.com";
            var user = new User
            {
                UserId = Guid.NewGuid(),
                Name = "User Test",
                Email = email
            };

            _userRepoMock
                .Setup(r => r.GetByEmailAsync(email))
                .ReturnsAsync(user);

            // Act
            var result = await _controller.GetByEmail(email);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsType<User>(ok.Value);
            Assert.Equal(email, value.Email);
        }

        [Fact]
        public async Task GetByEmail_NotFound_Returns404()
        {
            // Arrange
            var email = "missing@test.com";

            _userRepoMock
                .Setup(r => r.GetByEmailAsync(email))
                .ReturnsAsync((User?)null);

            // Act
            var result = await _controller.GetByEmail(email);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        #endregion

        #region Create

        [Fact]
        public async Task Create_InvalidModel_Returns400()
        {
            // Arrange
            var user = new User();
            _controller.ModelState.AddModelError("Email", "Required");

            // Act
            var result = await _controller.Create(user);

            // Assert
            var bad = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.IsType<SerializableError>(bad.Value); // ModelState
        }

        [Fact]
        public async Task Create_Valid_Returns201Created()
        {
            // Arrange
            var newId = Guid.NewGuid();
            var user = new User
            {
                UserId = Guid.Empty,
                Name = "User Test",
                Email = "user@test.com",
                PasswordHash = "hash",
                Role = "USER"
            };

            _userRepoMock
                .Setup(r => r.CreateAsync(user))
                .ReturnsAsync(newId);

            // Act
            var result = await _controller.Create(user);

            // Assert
            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            var value = Assert.IsType<User>(created.Value);

            Assert.Equal(nameof(UsersController.GetById), created.ActionName);
            Assert.Equal(newId, value.UserId);
            Assert.Equal(newId, created.RouteValues?["id"]);
        }

        #endregion

        #region Update

        [Fact]
        public async Task Update_IdMismatch_Returns400()
        {
            // Arrange
            var id = Guid.NewGuid();
            var user = new User
            {
                UserId = Guid.NewGuid(), // diferente
                Name = "User Test",
                Email = "user@test.com"
            };

            // Act
            var result = await _controller.Update(id, user);

            // Assert
            var bad = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("ID do URL não coincide com o corpo do pedido.", bad.Value);
        }

        [Fact]
        public async Task Update_InvalidModel_Returns400()
        {
            // Arrange
            var id = Guid.NewGuid();
            var user = new User
            {
                UserId = id,
                Name = "User Test",
                Email = "user@test.com"
            };

            _controller.ModelState.AddModelError("Email", "Required");

            // Act
            var result = await _controller.Update(id, user);

            // Assert
            var bad = Assert.IsType<BadRequestObjectResult>(result);
            Assert.IsType<SerializableError>(bad.Value);
        }

        [Fact]
        public async Task Update_UserNotFound_Returns404()
        {
            // Arrange
            var id = Guid.NewGuid();
            var user = new User
            {
                UserId = id,
                Name = "User Test",
                Email = "user@test.com"
            };

            _userRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((User?)null);

            // Act
            var result = await _controller.Update(id, user);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Update_RepoReturnsFalse_Returns500()
        {
            // Arrange
            var id = Guid.NewGuid();
            var user = new User
            {
                UserId = id,
                Name = "User Test",
                Email = "user@test.com"
            };

            _userRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(user);

            _userRepoMock
                .Setup(r => r.UpdateAsync(user))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.Update(id, user);

            // Assert
            var obj = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, obj.StatusCode);
            Assert.Equal("Erro ao atualizar o utilizador.", obj.Value);
        }

        [Fact]
        public async Task Update_Success_ReturnsNoContent()
        {
            // Arrange
            var id = Guid.NewGuid();
            var user = new User
            {
                UserId = id,
                Name = "User Test",
                Email = "user@test.com"
            };

            _userRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(user);

            _userRepoMock
                .Setup(r => r.UpdateAsync(user))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.Update(id, user);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        #endregion

        #region Delete

        [Fact]
        public async Task Delete_UserNotFound_Returns404()
        {
            // Arrange
            var id = Guid.NewGuid();

            _userRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((User?)null);

            // Act
            var result = await _controller.Delete(id);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Delete_RepoReturnsFalse_Returns500()
        {
            // Arrange
            var id = Guid.NewGuid();
            var user = new User
            {
                UserId = id,
                Name = "User Test",
                Email = "user@test.com"
            };

            _userRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(user);

            _userRepoMock
                .Setup(r => r.DeleteAsync(id))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.Delete(id);

            // Assert
            var obj = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, obj.StatusCode);
            Assert.Equal("Erro ao apagar o utilizador.", obj.Value);
        }

        [Fact]
        public async Task Delete_Success_ReturnsNoContent()
        {
            // Arrange
            var id = Guid.NewGuid();
            var user = new User
            {
                UserId = id,
                Name = "User Test",
                Email = "user@test.com"
            };

            _userRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(user);

            _userRepoMock
                .Setup(r => r.DeleteAsync(id))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.Delete(id);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        #endregion
    }
}
