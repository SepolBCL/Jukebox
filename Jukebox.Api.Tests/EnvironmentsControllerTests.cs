using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Jukebox.Api.Controllers;
using Jukebox.Api.Models.DTOs;
using Jukebox.Api.Models.Entities;
using Jukebox.Api.Repositories.Interfaces;
using Jukebox.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace Jukebox.Api.Tests.Controllers
{
    public class EnvironmentsControllerTests
    {
        private readonly Mock<IEnvironmentRepository> _envRepoMock;
        private readonly Mock<ISensorReadingRepository> _sensorRepoMock;
        private readonly Mock<IWeatherService> _weatherServiceMock;
        private readonly EnvironmentsController _controller;

        public EnvironmentsControllerTests()
        {
            _envRepoMock = new Mock<IEnvironmentRepository>();
            _sensorRepoMock = new Mock<ISensorReadingRepository>();
            _weatherServiceMock = new Mock<IWeatherService>();

            _controller = new EnvironmentsController(
                _envRepoMock.Object,
                _sensorRepoMock.Object,
                _weatherServiceMock.Object);
        }

        #region GetAll

        [Fact]
        public async Task GetAll_ReturnsOk_WithList()
        {
            // Arrange
            var environments = new List<SmartEnvironment>
            {
                new SmartEnvironment { EnvironmentId = Guid.NewGuid(), Name = "Sala A" },
                new SmartEnvironment { EnvironmentId = Guid.NewGuid(), Name = "Sala B" }
            };

            _envRepoMock
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(environments);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsAssignableFrom<IEnumerable<SmartEnvironment>>(ok.Value);
            Assert.Equal(2, value.Count());
        }

        [Fact]
        public async Task GetAll_OnException_Returns500()
        {
            // Arrange
            _envRepoMock
                .Setup(r => r.GetAllAsync())
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _controller.GetAll();

            // Assert
            var obj = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(500, obj.StatusCode);
        }

        #endregion

        #region GetById

        [Fact]
        public async Task GetById_ExistingId_ReturnsOk()
        {
            // Arrange
            var id = Guid.NewGuid();
            var env = new SmartEnvironment { EnvironmentId = id, Name = "Sala A" };

            _envRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(env);

            // Act
            var result = await _controller.GetById(id);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsType<SmartEnvironment>(ok.Value);
            Assert.Equal(id, value.EnvironmentId);
        }

        [Fact]
        public async Task GetById_NotFound_Returns404()
        {
            // Arrange
            var id = Guid.NewGuid();

            _envRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((SmartEnvironment?)null);

            // Act
            var result = await _controller.GetById(id);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetById_OnException_Returns500()
        {
            // Arrange
            var id = Guid.NewGuid();

            _envRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _controller.GetById(id);

            // Assert
            var obj = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(500, obj.StatusCode);
        }

        #endregion

        #region GetByCity

        [Fact]
        public async Task GetByCity_EmptyCity_Returns400()
        {
            // Act
            var result = await _controller.GetByCity(" ");

            // Assert
            var bad = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal("O parâmetro 'city' é obrigatório.", bad.Value);
        }

        [Fact]
        public async Task GetByCity_ValidCity_ReturnsOk()
        {
            // Arrange
            var city = "Barcelos";
            var envs = new List<SmartEnvironment>
            {
                new SmartEnvironment { EnvironmentId = Guid.NewGuid(), Name = "Sala A", City = city }
            };

            _envRepoMock
                .Setup(r => r.GetByCityAsync(city))
                .ReturnsAsync(envs);

            // Act
            var result = await _controller.GetByCity(city);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsAssignableFrom<IEnumerable<SmartEnvironment>>(ok.Value);
            Assert.Single(value);
        }

        [Fact]
        public async Task GetByCity_OnException_Returns500()
        {
            // Arrange
            var city = "Barcelos";

            _envRepoMock
                .Setup(r => r.GetByCityAsync(city))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _controller.GetByCity(city);

            // Assert
            var obj = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(500, obj.StatusCode);
        }

        #endregion

        #region Create

        [Fact]
        public async Task Create_InvalidModel_Returns400()
        {
            // Arrange
            var env = new SmartEnvironment();
            _controller.ModelState.AddModelError("Name", "Required");

            // Act
            var result = await _controller.Create(env);

            // Assert
            var bad = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal("Os dados enviados não são válidos. Verifique os campos obrigatórios.", bad.Value);
        }

        [Fact]
        public async Task Create_ValidEnv_Returns201Created()
        {
            // Arrange
            var newId = Guid.NewGuid();
            var env = new SmartEnvironment
            {
                Name = "Sala de Estudo",
                City = "Barcelos"
            };

            _envRepoMock
                .Setup(r => r.CreateAsync(env))
                .ReturnsAsync(newId);

            // Act
            var result = await _controller.Create(env);

            // Assert
            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            var value = Assert.IsType<SmartEnvironment>(created.Value);

            Assert.Equal(nameof(EnvironmentsController.GetById), created.ActionName);
            Assert.Equal(newId, value.EnvironmentId);
        }

        [Fact]
        public async Task Create_OnException_Returns500()
        {
            // Arrange
            var env = new SmartEnvironment
            {
                Name = "Sala",
                City = "Barcelos"
            };

            _envRepoMock
                .Setup(r => r.CreateAsync(env))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _controller.Create(env);

            // Assert
            var obj = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(500, obj.StatusCode);
        }

        #endregion

        #region Update

        [Fact]
        public async Task Update_IdMismatch_Returns400()
        {
            // Arrange
            var id = Guid.NewGuid();
            var env = new SmartEnvironment { EnvironmentId = Guid.NewGuid() };

            // Act
            var result = await _controller.Update(id, env);

            // Assert
            var bad = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(
                "O ID indicado no URL não coincide com o ID do ambiente enviado no corpo do pedido.",
                bad.Value);
        }

        [Fact]
        public async Task Update_InvalidModel_Returns400()
        {
            // Arrange
            var id = Guid.NewGuid();
            var env = new SmartEnvironment { EnvironmentId = id };

            _controller.ModelState.AddModelError("Name", "Required");

            // Act
            var result = await _controller.Update(id, env);

            // Assert
            var bad = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Os dados enviados não são válidos. Verifique os campos obrigatórios.", bad.Value);
        }

        [Fact]
        public async Task Update_NotFound_Returns404()
        {
            // Arrange
            var id = Guid.NewGuid();
            var env = new SmartEnvironment { EnvironmentId = id };

            _envRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((SmartEnvironment?)null);

            // Act
            var result = await _controller.Update(id, env);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Update_RepoReturnsFalse_Returns500()
        {
            // Arrange
            var id = Guid.NewGuid();
            var env = new SmartEnvironment { EnvironmentId = id };

            _envRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(env);

            _envRepoMock
                .Setup(r => r.UpdateAsync(env))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.Update(id, env);

            // Assert
            var obj = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, obj.StatusCode);
        }

        [Fact]
        public async Task Update_Sucess_ReturnsNoContent()
        {
            // Arrange
            var id = Guid.NewGuid();
            var env = new SmartEnvironment { EnvironmentId = id };

            _envRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(env);

            _envRepoMock
                .Setup(r => r.UpdateAsync(env))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.Update(id, env);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Update_OnException_Returns500()
        {
            // Arrange
            var id = Guid.NewGuid();
            var env = new SmartEnvironment { EnvironmentId = id };

            _envRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _controller.Update(id, env);

            // Assert
            var obj = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, obj.StatusCode);
        }

        #endregion

        #region Delete

        [Fact]
        public async Task Delete_NotFound_Returns404()
        {
            // Arrange
            var id = Guid.NewGuid();

            _envRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((SmartEnvironment?)null);

            // Act
            var result = await _controller.Delete(id);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Delete_RepoReturnsFalse_Returns500()
        {
            // Arrange
            var id = Guid.NewGuid();
            var env = new SmartEnvironment { EnvironmentId = id };

            _envRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(env);

            _envRepoMock
                .Setup(r => r.DeleteAsync(id))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.Delete(id);

            // Assert
            var obj = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, obj.StatusCode);
        }

        [Fact]
        public async Task Delete_Success_ReturnsNoContent()
        {
            // Arrange
            var id = Guid.NewGuid();
            var env = new SmartEnvironment { EnvironmentId = id };

            _envRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(env);

            _envRepoMock
                .Setup(r => r.DeleteAsync(id))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.Delete(id);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Delete_OnException_Returns500()
        {
            // Arrange
            var id = Guid.NewGuid();

            _envRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _controller.Delete(id);

            // Assert
            var obj = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, obj.StatusCode);
        }

        #endregion

        #region GetStatus

        [Fact]
        public async Task GetStatus_NotFoundEnv_Returns404()
        {
            // Arrange
            var id = Guid.NewGuid();

            _envRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((SmartEnvironment?)null);

            // Act
            var result = await _controller.GetStatus(id);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetStatus_NoCityConfigured_ReturnsMessageWithoutWeather()
        {
            // Arrange
            var id = Guid.NewGuid();
            var env = new SmartEnvironment
            {
                EnvironmentId = id,
                Name = "Sala A",
                City = null
            };

            _envRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(env);

            _sensorRepoMock
                .Setup(r => r.GetLatestForEnvironmentAsync(id, 1))
                .ReturnsAsync(Array.Empty<SensorReading>());

            // Act
            var result = await _controller.GetStatus(id);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsType<EnvironmentStatusDto>(ok.Value);

            Assert.Same(env, value.Environment);
            Assert.Null(value.ExternalWeather);
            Assert.NotNull(value.ExternalWeatherMessage);
        }

        [Fact]
        public async Task GetStatus_WeatherNull_ReturnsMessage()
        {
            // Arrange
            var id = Guid.NewGuid();
            var env = new SmartEnvironment
            {
                EnvironmentId = id,
                Name = "Sala A",
                City = "CidadeInvalida"
            };

            _envRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(env);

            _sensorRepoMock
                .Setup(r => r.GetLatestForEnvironmentAsync(id, 1))
                .ReturnsAsync(Array.Empty<SensorReading>());

            _weatherServiceMock
                .Setup(s => s.GetCurrentWeatherAsync(env.City))
                .ReturnsAsync((WeatherInfoDto?)null);

            // Act
            var result = await _controller.GetStatus(id);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsType<EnvironmentStatusDto>(ok.Value);

            Assert.Null(value.ExternalWeather);
            Assert.NotNull(value.ExternalWeatherMessage);
            Assert.Contains("Não foi possível obter dados de meteorologia", value.ExternalWeatherMessage!);
        }

        [Fact]
        public async Task GetStatus_OnException_Returns500()
        {
            // Arrange
            var id = Guid.NewGuid();

            _envRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _controller.GetStatus(id);

            // Assert
            var obj = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(500, obj.StatusCode);
        }

        #endregion
    }
}
