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
    public class MusicsControllerTests
    {
        private readonly Mock<IMusicRepository> _musicRepoMock;
        private readonly Mock<IMusicExternalMetadataRepository> _metadataRepoMock;
        private readonly MusicsController _controller;

        public MusicsControllerTests()
        {
            _musicRepoMock = new Mock<IMusicRepository>();
            _metadataRepoMock = new Mock<IMusicExternalMetadataRepository>();

            _controller = new MusicsController(
                _musicRepoMock.Object,
                _metadataRepoMock.Object);
        }

        #region GetAll

        [Fact]
        public async Task GetAll_ReturnsOk_WithList()
        {
            // Arrange
            var musics = new List<Music>
            {
                new Music { MusicId = Guid.NewGuid(), Title = "Song 1" },
                new Music { MusicId = Guid.NewGuid(), Title = "Song 2" }
            };

            _musicRepoMock
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(musics);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsAssignableFrom<IEnumerable<Music>>(ok.Value);
            Assert.Equal(2, value.Count());
        }

        [Fact]
        public async Task GetAll_OnException_Returns500()
        {
            // Arrange
            _musicRepoMock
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
            var music = new Music { MusicId = id, Title = "Song 1" };

            _musicRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(music);

            // Act
            var result = await _controller.GetById(id);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsType<Music>(ok.Value);
            Assert.Equal(id, value.MusicId);
        }

        [Fact]
        public async Task GetById_NotFound_Returns404()
        {
            // Arrange
            var id = Guid.NewGuid();

            _musicRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((Music?)null);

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

            _musicRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _controller.GetById(id);

            // Assert
            var obj = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(500, obj.StatusCode);
        }

        #endregion

        #region GetByArtist

        [Fact]
        public async Task GetByArtist_EmptyParam_Returns400()
        {
            // Act
            var result = await _controller.GetByArtist(" ");

            // Assert
            var bad = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal("O parâmetro 'artistName' é obrigatório.", bad.Value);
        }

        [Fact]
        public async Task GetByArtist_Valid_ReturnsOk()
        {
            // Arrange
            var artist = "Foo Fighters";
            var musics = new List<Music>
            {
                new Music { MusicId = Guid.NewGuid(), Title = "Everlong", Artist = artist }
            };

            _musicRepoMock
                .Setup(r => r.GetByArtistAsync(artist))
                .ReturnsAsync(musics);

            // Act
            var result = await _controller.GetByArtist(artist);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsAssignableFrom<IEnumerable<Music>>(ok.Value);
            Assert.Single(value);
        }

        [Fact]
        public async Task GetByArtist_OnException_Returns500()
        {
            // Arrange
            var artist = "Foo Fighters";

            _musicRepoMock
                .Setup(r => r.GetByArtistAsync(artist))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _controller.GetByArtist(artist);

            // Assert
            var obj = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(500, obj.StatusCode);
        }

        #endregion

        #region SearchByTitle

        [Fact]
        public async Task SearchByTitle_EmptyParam_Returns400()
        {
            // Act
            var result = await _controller.SearchByTitle(" ");

            // Assert
            var bad = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal("O parâmetro 'title' é obrigatório.", bad.Value);
        }

        [Fact]
        public async Task SearchByTitle_Valid_ReturnsOk()
        {
            // Arrange
            var title = "Ever";
            var musics = new List<Music>
            {
                new Music { MusicId = Guid.NewGuid(), Title = "Everlong" }
            };

            _musicRepoMock
                .Setup(r => r.SearchByTitleAsync(title))
                .ReturnsAsync(musics);

            // Act
            var result = await _controller.SearchByTitle(title);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsAssignableFrom<IEnumerable<Music>>(ok.Value);
            Assert.Single(value);
        }

        [Fact]
        public async Task SearchByTitle_OnException_Returns500()
        {
            // Arrange
            var title = "Ever";

            _musicRepoMock
                .Setup(r => r.SearchByTitleAsync(title))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _controller.SearchByTitle(title);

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
            var music = new Music();
            _controller.ModelState.AddModelError("Title", "Required");

            // Act
            var result = await _controller.Create(music);

            // Assert
            var bad = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal("Os dados enviados não são válidos. Verifique os campos obrigatórios.", bad.Value);
        }

        [Fact]
        public async Task Create_Valid_Returns201Created()
        {
            // Arrange
            var newId = Guid.NewGuid();
            var music = new Music
            {
                Title = "Everlong",
                Artist = "Foo Fighters",
                Album = "The Colour and the Shape"
            };

            _musicRepoMock
                .Setup(r => r.CreateAsync(music))
                .ReturnsAsync(newId);

            // Act
            var result = await _controller.Create(music);

            // Assert
            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            var value = Assert.IsType<Music>(created.Value);

            Assert.Equal(nameof(MusicsController.GetById), created.ActionName);
            Assert.Equal(newId, value.MusicId);
        }

        [Fact]
        public async Task Create_OnException_Returns500()
        {
            // Arrange
            var music = new Music
            {
                Title = "Everlong",
                Artist = "Foo Fighters"
            };

            _musicRepoMock
                .Setup(r => r.CreateAsync(music))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _controller.Create(music);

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
            var music = new Music { MusicId = Guid.NewGuid() };

            // Act
            var result = await _controller.Update(id, music);

            // Assert
            var bad = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(
                "O ID indicado no URL não coincide com o ID da música enviada no corpo do pedido.",
                bad.Value);
        }

        [Fact]
        public async Task Update_InvalidModel_Returns400()
        {
            // Arrange
            var id = Guid.NewGuid();
            var music = new Music { MusicId = id };

            _controller.ModelState.AddModelError("Title", "Required");

            // Act
            var result = await _controller.Update(id, music);

            // Assert
            var bad = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Os dados enviados não são válidos. Verifique os campos obrigatórios.", bad.Value);
        }

        [Fact]
        public async Task Update_NotFound_Returns404()
        {
            // Arrange
            var id = Guid.NewGuid();
            var music = new Music { MusicId = id };

            _musicRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((Music?)null);

            // Act
            var result = await _controller.Update(id, music);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Update_RepoReturnsFalse_Returns500()
        {
            // Arrange
            var id = Guid.NewGuid();
            var music = new Music { MusicId = id };

            _musicRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(music);

            _musicRepoMock
                .Setup(r => r.UpdateAsync(music))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.Update(id, music);

            // Assert
            var obj = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, obj.StatusCode);
        }

        [Fact]
        public async Task Update_Success_ReturnsNoContent()
        {
            // Arrange
            var id = Guid.NewGuid();
            var music = new Music { MusicId = id };

            _musicRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(music);

            _musicRepoMock
                .Setup(r => r.UpdateAsync(music))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.Update(id, music);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Update_OnException_Returns500()
        {
            // Arrange
            var id = Guid.NewGuid();
            var music = new Music { MusicId = id };

            _musicRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _controller.Update(id, music);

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

            _musicRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((Music?)null);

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
            var music = new Music { MusicId = id };

            _musicRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(music);

            _musicRepoMock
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
            var music = new Music { MusicId = id };

            _musicRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(music);

            _musicRepoMock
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

            _musicRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _controller.Delete(id);

            // Assert
            var obj = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, obj.StatusCode);
        }

        #endregion

        #region GetExternalMetadata

        [Fact]
        public async Task GetExternalMetadata_MusicNotFound_Returns404()
        {
            // Arrange
            var id = Guid.NewGuid();

            _musicRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((Music?)null);

            // Act
            var result = await _controller.GetExternalMetadata(id);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetExternalMetadata_MetadataNotFound_Returns404()
        {
            // Arrange
            var id = Guid.NewGuid();
            var music = new Music { MusicId = id, Title = "Song 1" };

            _musicRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(music);

            _metadataRepoMock
                .Setup(r => r.GetByMusicIdAsync(id))
                .ReturnsAsync((MusicExternalMetadata?)null);

            // Act
            var result = await _controller.GetExternalMetadata(id);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetExternalMetadata_Success_ReturnsOk()
        {
            // Arrange
            var id = Guid.NewGuid();
            var music = new Music { MusicId = id, Title = "Song 1" };
            var metadata = new MusicExternalMetadata
            {
                MusicId = id,
                Provider = "Spotify",
                ExternalId = "abc123"
            };

            _musicRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(music);

            _metadataRepoMock
                .Setup(r => r.GetByMusicIdAsync(id))
                .ReturnsAsync(metadata);

            // Act
            var result = await _controller.GetExternalMetadata(id);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsType<MusicExternalMetadata>(ok.Value);
            Assert.Equal(id, value.MusicId);
        }

        [Fact]
        public async Task GetExternalMetadata_OnException_Returns500()
        {
            // Arrange
            var id = Guid.NewGuid();

            _musicRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _controller.GetExternalMetadata(id);

            // Assert
            var obj = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(500, obj.StatusCode);
        }

        #endregion
    }
}
