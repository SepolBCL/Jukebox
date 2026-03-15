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
    public class SensorReadingsControllerTests
    {
        private readonly Mock<ISensorReadingRepository> _readingRepoMock;
        private readonly Mock<IEnvironmentRepository> _environmentRepoMock;
        private readonly SensorReadingsController _controller;

        public SensorReadingsControllerTests()
        {
            _readingRepoMock = new Mock<ISensorReadingRepository>();
            _environmentRepoMock = new Mock<IEnvironmentRepository>();

            _controller = new SensorReadingsController(
                _readingRepoMock.Object,
                _environmentRepoMock.Object);
        }

        #region GetAll

        [Fact]
        public async Task GetAll_ReturnsOk_WithList()
        {
            // Arrange
            var readings = new List<SensorReading>
            {
                new SensorReading { ReadingId = 1, EnvironmentId = Guid.NewGuid() },
                new SensorReading { ReadingId = 2, EnvironmentId = Guid.NewGuid() }
            };

            _readingRepoMock
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(readings);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsAssignableFrom<IEnumerable<SensorReading>>(ok.Value);
            Assert.Equal(2, value.Count());
        }

        [Fact]
        public async Task GetAll_OnException_Returns500()
        {
            // Arrange
            _readingRepoMock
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
        public async Task GetById_Existing_ReturnsOk()
        {
            // Arrange
            long id = 10;
            var reading = new SensorReading { ReadingId = id, EnvironmentId = Guid.NewGuid() };

            _readingRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(reading);

            // Act
            var result = await _controller.GetById(id);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsType<SensorReading>(ok.Value);
            Assert.Equal(id, value.ReadingId);
        }

        [Fact]
        public async Task GetById_NotFound_Returns404()
        {
            // Arrange
            long id = 10;

            _readingRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((SensorReading?)null);

            // Act
            var result = await _controller.GetById(id);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetById_OnException_Returns500()
        {
            // Arrange
            long id = 10;

            _readingRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _controller.GetById(id);

            // Assert
            var obj = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(500, obj.StatusCode);
        }

        #endregion

        #region GetByEnvironment

        [Fact]
        public async Task GetByEnvironment_EnvNotFound_Returns404()
        {
            // Arrange
            var envId = Guid.NewGuid();

            _environmentRepoMock
                .Setup(r => r.GetByIdAsync(envId))
                .ReturnsAsync((SmartEnvironment?)null);

            // Act
            var result = await _controller.GetByEnvironment(envId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetByEnvironment_ExistingEnv_ReturnsOk()
        {
            // Arrange
            var envId = Guid.NewGuid();
            var env = new SmartEnvironment { EnvironmentId = envId, Name = "Sala A" };

            var readings = new List<SensorReading>
            {
                new SensorReading { ReadingId = 1, EnvironmentId = envId }
            };

            _environmentRepoMock
                .Setup(r => r.GetByIdAsync(envId))
                .ReturnsAsync(env);

            _readingRepoMock
                .Setup(r => r.GetByEnvironmentAsync(envId))
                .ReturnsAsync(readings);

            // Act
            var result = await _controller.GetByEnvironment(envId);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsAssignableFrom<IEnumerable<SensorReading>>(ok.Value);
            Assert.Single(value);
        }

        [Fact]
        public async Task GetByEnvironment_OnException_Returns500()
        {
            // Arrange
            var envId = Guid.NewGuid();
            var env = new SmartEnvironment { EnvironmentId = envId, Name = "Sala A" };

            _environmentRepoMock
                .Setup(r => r.GetByIdAsync(envId))
                .ReturnsAsync(env);

            _readingRepoMock
                .Setup(r => r.GetByEnvironmentAsync(envId))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _controller.GetByEnvironment(envId);

            // Assert
            var obj = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(500, obj.StatusCode);
        }

        #endregion

        #region GetLatestForEnvironment

        [Fact]
        public async Task GetLatestForEnvironment_InvalidCount_Returns400()
        {
            // Arrange
            var envId = Guid.NewGuid();

            // Act
            var result = await _controller.GetLatestForEnvironment(envId, 0);

            // Assert
            var bad = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal("O parâmetro 'count' deve ser maior que zero.", bad.Value);
        }

        [Fact]
        public async Task GetLatestForEnvironment_EnvNotFound_Returns404()
        {
            // Arrange
            var envId = Guid.NewGuid();

            _environmentRepoMock
                .Setup(r => r.GetByIdAsync(envId))
                .ReturnsAsync((SmartEnvironment?)null);

            // Act
            var result = await _controller.GetLatestForEnvironment(envId, 5);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetLatestForEnvironment_Valid_ReturnsOk()
        {
            // Arrange
            var envId = Guid.NewGuid();
            var env = new SmartEnvironment { EnvironmentId = envId, Name = "Sala A" };

            var readings = new List<SensorReading>
            {
                new SensorReading { ReadingId = 1, EnvironmentId = envId },
                new SensorReading { ReadingId = 2, EnvironmentId = envId }
            };

            _environmentRepoMock
                .Setup(r => r.GetByIdAsync(envId))
                .ReturnsAsync(env);

            _readingRepoMock
                .Setup(r => r.GetLatestForEnvironmentAsync(envId, 5))
                .ReturnsAsync(readings);

            // Act
            var result = await _controller.GetLatestForEnvironment(envId, 5);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsAssignableFrom<IEnumerable<SensorReading>>(ok.Value);
            Assert.Equal(2, value.Count());
        }

        [Fact]
        public async Task GetLatestForEnvironment_OnException_Returns500()
        {
            // Arrange
            var envId = Guid.NewGuid();
            var env = new SmartEnvironment { EnvironmentId = envId, Name = "Sala A" };

            _environmentRepoMock
                .Setup(r => r.GetByIdAsync(envId))
                .ReturnsAsync(env);

            _readingRepoMock
                .Setup(r => r.GetLatestForEnvironmentAsync(envId, 5))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _controller.GetLatestForEnvironment(envId, 5);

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
            var reading = new SensorReading();
            _controller.ModelState.AddModelError("EnvironmentId", "Required");

            // Act
            var result = await _controller.Create(reading);

            // Assert
            var bad = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal("Os dados enviados não são válidos. Verifique os campos obrigatórios.", bad.Value);
        }

        [Fact]
        public async Task Create_EnvironmentNotFound_Returns404()
        {
            // Arrange
            var envId = Guid.NewGuid();
            var reading = new SensorReading
            {
                EnvironmentId = envId
            };

            _environmentRepoMock
                .Setup(r => r.GetByIdAsync(envId))
                .ReturnsAsync((SmartEnvironment?)null);

            // Act
            var result = await _controller.Create(reading);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task Create_Valid_Returns201Created()
        {
            // Arrange
            var envId = Guid.NewGuid();
            var env = new SmartEnvironment { EnvironmentId = envId, Name = "Sala A" };

            var reading = new SensorReading
            {
                EnvironmentId = envId,
                Temperature = 22,
                Humidity = 40
            };

            long newId = 123;

            _environmentRepoMock
                .Setup(r => r.GetByIdAsync(envId))
                .ReturnsAsync(env);

            _readingRepoMock
                .Setup(r => r.CreateAsync(reading))
                .ReturnsAsync(newId);

            // Act
            var result = await _controller.Create(reading);

            // Assert
            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            var value = Assert.IsType<SensorReading>(created.Value);

            Assert.Equal(nameof(SensorReadingsController.GetById), created.ActionName);
            Assert.Equal(newId, value.ReadingId);
        }

        [Fact]
        public async Task Create_OnException_Returns500()
        {
            // Arrange
            var envId = Guid.NewGuid();
            var env = new SmartEnvironment { EnvironmentId = envId, Name = "Sala A" };

            var reading = new SensorReading
            {
                EnvironmentId = envId,
                Temperature = 22
            };

            _environmentRepoMock
                .Setup(r => r.GetByIdAsync(envId))
                .ReturnsAsync(env);

            _readingRepoMock
                .Setup(r => r.CreateAsync(reading))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _controller.Create(reading);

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
            long id = 1;
            var reading = new SensorReading { ReadingId = 2 };

            // Act
            var result = await _controller.Update(id, reading);

            // Assert
            var bad = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(
                "O ID indicado no URL não coincide com o ID da leitura enviada no corpo do pedido.",
                bad.Value);
        }

        [Fact]
        public async Task Update_InvalidModel_Returns400()
        {
            // Arrange
            long id = 1;
            var reading = new SensorReading { ReadingId = id };

            _controller.ModelState.AddModelError("EnvironmentId", "Required");

            // Act
            var result = await _controller.Update(id, reading);

            // Assert
            var bad = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Os dados enviados não são válidos. Verifique os campos obrigatórios.", bad.Value);
        }

        [Fact]
        public async Task Update_ReadingNotFound_Returns404()
        {
            // Arrange
            long id = 1;
            var reading = new SensorReading { ReadingId = id, EnvironmentId = Guid.NewGuid() };

            _readingRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((SensorReading?)null);

            // Act
            var result = await _controller.Update(id, reading);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Update_EnvironmentNotFound_Returns404()
        {
            // Arrange
            long id = 1;
            var envId = Guid.NewGuid();
            var reading = new SensorReading { ReadingId = id, EnvironmentId = envId };

            _readingRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(new SensorReading { ReadingId = id, EnvironmentId = envId });

            _environmentRepoMock
                .Setup(r => r.GetByIdAsync(envId))
                .ReturnsAsync((SmartEnvironment?)null);

            // Act
            var result = await _controller.Update(id, reading);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Update_RepoReturnsFalse_Returns500()
        {
            // Arrange
            long id = 1;
            var envId = Guid.NewGuid();
            var reading = new SensorReading { ReadingId = id, EnvironmentId = envId };

            _readingRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(new SensorReading { ReadingId = id, EnvironmentId = envId });

            _environmentRepoMock
                .Setup(r => r.GetByIdAsync(envId))
                .ReturnsAsync(new SmartEnvironment { EnvironmentId = envId, Name = "Sala A" });

            _readingRepoMock
                .Setup(r => r.UpdateAsync(reading))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.Update(id, reading);

            // Assert
            var obj = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, obj.StatusCode);
        }

        [Fact]
        public async Task Update_Success_ReturnsNoContent()
        {
            // Arrange
            long id = 1;
            var envId = Guid.NewGuid();
            var reading = new SensorReading { ReadingId = id, EnvironmentId = envId };

            _readingRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(new SensorReading { ReadingId = id, EnvironmentId = envId });

            _environmentRepoMock
                .Setup(r => r.GetByIdAsync(envId))
                .ReturnsAsync(new SmartEnvironment { EnvironmentId = envId, Name = "Sala A" });

            _readingRepoMock
                .Setup(r => r.UpdateAsync(reading))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.Update(id, reading);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Update_OnException_Returns500()
        {
            // Arrange
            long id = 1;
            var envId = Guid.NewGuid();
            var reading = new SensorReading { ReadingId = id, EnvironmentId = envId };

            _readingRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _controller.Update(id, reading);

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
            long id = 1;

            _readingRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((SensorReading?)null);

            // Act
            var result = await _controller.Delete(id);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Delete_RepoReturnsFalse_Returns500()
        {
            // Arrange
            long id = 1;

            _readingRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(new SensorReading { ReadingId = id, EnvironmentId = Guid.NewGuid() });

            _readingRepoMock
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
            long id = 1;

            _readingRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(new SensorReading { ReadingId = id, EnvironmentId = Guid.NewGuid() });

            _readingRepoMock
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
            long id = 1;

            _readingRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _controller.Delete(id);

            // Assert
            var obj = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, obj.StatusCode);
        }

        #endregion
    }
}
