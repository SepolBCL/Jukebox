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
    public class CollectionsControllerTests
    {
        private readonly Mock<ICollectionRepository> _collectionRepoMock;
        private readonly Mock<IMusicRepository> _musicRepoMock;
        private readonly Mock<ICollectionMusicRepository> _collectionMusicRepoMock;
        private readonly CollectionsController _controller;

        public CollectionsControllerTests()
        {
            _collectionRepoMock = new Mock<ICollectionRepository>();
            _musicRepoMock = new Mock<IMusicRepository>();
            _collectionMusicRepoMock = new Mock<ICollectionMusicRepository>();

            _controller = new CollectionsController(
                _collectionRepoMock.Object,
                _musicRepoMock.Object,
                _collectionMusicRepoMock.Object);
        }

        #region GetAll

        [Fact]
        public async Task GetAll_ReturnsOk_WithList()
        {
            // Arrange
            var collections = new List<MusicCollection>
            {
                new MusicCollection { CollectionId = Guid.NewGuid(), Title = "Playlist A" },
                new MusicCollection { CollectionId = Guid.NewGuid(), Title = "Playlist B" }
            };

            _collectionRepoMock
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(collections);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsAssignableFrom<IEnumerable<MusicCollection>>(ok.Value);
            Assert.Equal(2, value.Count());
        }

        [Fact]
        public async Task GetAll_OnException_Returns500()
        {
            // Arrange
            _collectionRepoMock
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
            var collection = new MusicCollection { CollectionId = id, Title = "Playlist A" };

            _collectionRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(collection);

            // Act
            var result = await _controller.GetById(id);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsType<MusicCollection>(ok.Value);
            Assert.Equal(id, value.CollectionId);
        }

        [Fact]
        public async Task GetById_NotFound_Returns404()
        {
            // Arrange
            var id = Guid.NewGuid();

            _collectionRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((MusicCollection?)null);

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

            _collectionRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _controller.GetById(id);

            // Assert
            var obj = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(500, obj.StatusCode);
        }

        #endregion

        #region GetByOwner

        [Fact]
        public async Task GetByOwner_ReturnsOk_WithList()
        {
            // Arrange
            var ownerId = Guid.NewGuid();
            var collections = new List<MusicCollection>
            {
                new MusicCollection { CollectionId = Guid.NewGuid(), OwnerId = ownerId, Title = "C1" }
            };

            _collectionRepoMock
                .Setup(r => r.GetByOwnerAsync(ownerId))
                .ReturnsAsync(collections);

            // Act
            var result = await _controller.GetByOwner(ownerId);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsAssignableFrom<IEnumerable<MusicCollection>>(ok.Value);
            Assert.Single(value);
        }

        [Fact]
        public async Task GetByOwner_OnException_Returns500()
        {
            // Arrange
            var ownerId = Guid.NewGuid();

            _collectionRepoMock
                .Setup(r => r.GetByOwnerAsync(ownerId))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _controller.GetByOwner(ownerId);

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
            var title = "Chill";
            var collections = new List<MusicCollection>
            {
                new MusicCollection { CollectionId = Guid.NewGuid(), Title = "Chill Night" }
            };

            _collectionRepoMock
                .Setup(r => r.SearchByTitleAsync(title))
                .ReturnsAsync(collections);

            // Act
            var result = await _controller.SearchByTitle(title);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsAssignableFrom<IEnumerable<MusicCollection>>(ok.Value);
            Assert.Single(value);
        }

        [Fact]
        public async Task SearchByTitle_OnException_Returns500()
        {
            // Arrange
            var title = "Chill";

            _collectionRepoMock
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
            var collection = new MusicCollection();
            _controller.ModelState.AddModelError("Title", "Required");

            // Act
            var result = await _controller.Create(collection);

            // Assert
            var bad = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal("Os dados enviados não são válidos. Verifique os campos obrigatórios.", bad.Value);
        }

        [Fact]
        public async Task Create_ValidCollection_Returns201Created()
        {
            // Arrange
            var newId = Guid.NewGuid();
            var collection = new MusicCollection
            {
                Title = "Playlist Chill",
                Style = "Chill",
                OwnerId = Guid.NewGuid()
            };

            _collectionRepoMock
                .Setup(r => r.CreateAsync(collection))
                .ReturnsAsync(newId);

            // Act
            var result = await _controller.Create(collection);

            // Assert
            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            var value = Assert.IsType<MusicCollection>(created.Value);

            Assert.Equal(nameof(CollectionsController.GetById), created.ActionName);
            Assert.Equal(newId, value.CollectionId);
        }

        [Fact]
        public async Task Create_OnException_Returns500()
        {
            // Arrange
            var collection = new MusicCollection
            {
                Title = "Playlist Chill",
                OwnerId = Guid.NewGuid()
            };

            _collectionRepoMock
                .Setup(r => r.CreateAsync(collection))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _controller.Create(collection);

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
            var collection = new MusicCollection { CollectionId = Guid.NewGuid() };

            // Act
            var result = await _controller.Update(id, collection);

            // Assert
            var bad = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(
                "O ID indicado no URL não coincide com o ID da coleção enviada no corpo do pedido.",
                bad.Value);
        }

        [Fact]
        public async Task Update_InvalidModel_Returns400()
        {
            // Arrange
            var id = Guid.NewGuid();
            var collection = new MusicCollection { CollectionId = id };

            _controller.ModelState.AddModelError("Title", "Required");

            // Act
            var result = await _controller.Update(id, collection);

            // Assert
            var bad = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Os dados enviados não são válidos. Verifique os campos obrigatórios.", bad.Value);
        }

        [Fact]
        public async Task Update_NotFound_Returns404()
        {
            // Arrange
            var id = Guid.NewGuid();
            var collection = new MusicCollection { CollectionId = id };

            _collectionRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((MusicCollection?)null);

            // Act
            var result = await _controller.Update(id, collection);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Update_RepoReturnsFalse_Returns500()
        {
            // Arrange
            var id = Guid.NewGuid();
            var collection = new MusicCollection { CollectionId = id };

            _collectionRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(collection);

            _collectionRepoMock
                .Setup(r => r.UpdateAsync(collection))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.Update(id, collection);

            // Assert
            var obj = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, obj.StatusCode);
        }

        [Fact]
        public async Task Update_Success_ReturnsNoContent()
        {
            // Arrange
            var id = Guid.NewGuid();
            var collection = new MusicCollection { CollectionId = id };

            _collectionRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(collection);

            _collectionRepoMock
                .Setup(r => r.UpdateAsync(collection))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.Update(id, collection);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Update_OnException_Returns500()
        {
            // Arrange
            var id = Guid.NewGuid();
            var collection = new MusicCollection { CollectionId = id };

            _collectionRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _controller.Update(id, collection);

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

            _collectionRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((MusicCollection?)null);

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
            var collection = new MusicCollection { CollectionId = id };

            _collectionRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(collection);

            _collectionRepoMock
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
            var collection = new MusicCollection { CollectionId = id };

            _collectionRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(collection);

            _collectionRepoMock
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

            _collectionRepoMock
                .Setup(r => r.GetByIdAsync(id))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _controller.Delete(id);

            // Assert
            var obj = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, obj.StatusCode);
        }

        #endregion

        #region GetMusicsForCollection

        [Fact]
        public async Task GetMusicsForCollection_CollectionNotFound_Returns404()
        {
            // Arrange
            var collectionId = Guid.NewGuid();

            _collectionRepoMock
                .Setup(r => r.GetByIdAsync(collectionId))
                .ReturnsAsync((MusicCollection?)null);

            // Act
            var result = await _controller.GetMusicsForCollection(collectionId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetMusicsForCollection_ReturnsOk_WithList()
        {
            // Arrange
            var collectionId = Guid.NewGuid();
            var collection = new MusicCollection { CollectionId = collectionId, Title = "Playlist A" };

            var musics = new List<Music>
            {
                new Music { MusicId = Guid.NewGuid(), Title = "Song 1" },
                new Music { MusicId = Guid.NewGuid(), Title = "Song 2" }
            };

            _collectionRepoMock
                .Setup(r => r.GetByIdAsync(collectionId))
                .ReturnsAsync(collection);

            _collectionMusicRepoMock
                .Setup(r => r.GetMusicsForCollectionAsync(collectionId))
                .ReturnsAsync(musics);

            // Act
            var result = await _controller.GetMusicsForCollection(collectionId);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsAssignableFrom<IEnumerable<Music>>(ok.Value);
            Assert.Equal(2, value.Count());
        }

        [Fact]
        public async Task GetMusicsForCollection_OnException_Returns500()
        {
            // Arrange
            var collectionId = Guid.NewGuid();

            _collectionRepoMock
                .Setup(r => r.GetByIdAsync(collectionId))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _controller.GetMusicsForCollection(collectionId);

            // Assert
            var obj = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(500, obj.StatusCode);
        }

        #endregion

        #region AddMusicToCollection

        [Fact]
        public async Task AddMusicToCollection_CollectionNotFound_Returns404()
        {
            // Arrange
            var collectionId = Guid.NewGuid();
            var musicId = Guid.NewGuid();

            _collectionRepoMock
                .Setup(r => r.GetByIdAsync(collectionId))
                .ReturnsAsync((MusicCollection?)null);

            // Act
            var result = await _controller.AddMusicToCollection(collectionId, musicId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task AddMusicToCollection_MusicNotFound_Returns404()
        {
            // Arrange
            var collectionId = Guid.NewGuid();
            var musicId = Guid.NewGuid();

            _collectionRepoMock
                .Setup(r => r.GetByIdAsync(collectionId))
                .ReturnsAsync(new MusicCollection { CollectionId = collectionId });

            _musicRepoMock
                .Setup(r => r.GetByIdAsync(musicId))
                .ReturnsAsync((Music?)null);

            // Act
            var result = await _controller.AddMusicToCollection(collectionId, musicId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task AddMusicToCollection_AlreadyExists_ReturnsConflict()
        {
            // Arrange
            var collectionId = Guid.NewGuid();
            var musicId = Guid.NewGuid();

            _collectionRepoMock
                .Setup(r => r.GetByIdAsync(collectionId))
                .ReturnsAsync(new MusicCollection { CollectionId = collectionId });

            _musicRepoMock
                .Setup(r => r.GetByIdAsync(musicId))
                .ReturnsAsync(new Music { MusicId = musicId });

            _collectionMusicRepoMock
                .Setup(r => r.ExistsAsync(collectionId, musicId))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.AddMusicToCollection(collectionId, musicId);

            // Assert
            Assert.IsType<ConflictObjectResult>(result);
        }

        [Fact]
        public async Task AddMusicToCollection_AddReturnsFalse_Returns500()
        {
            // Arrange
            var collectionId = Guid.NewGuid();
            var musicId = Guid.NewGuid();

            _collectionRepoMock
                .Setup(r => r.GetByIdAsync(collectionId))
                .ReturnsAsync(new MusicCollection { CollectionId = collectionId });

            _musicRepoMock
                .Setup(r => r.GetByIdAsync(musicId))
                .ReturnsAsync(new Music { MusicId = musicId });

            _collectionMusicRepoMock
                .Setup(r => r.ExistsAsync(collectionId, musicId))
                .ReturnsAsync(false);

            _collectionMusicRepoMock
                .Setup(r => r.AddMusicToCollectionAsync(collectionId, musicId))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.AddMusicToCollection(collectionId, musicId);

            // Assert
            var obj = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, obj.StatusCode);
        }

        [Fact]
        public async Task AddMusicToCollection_Success_ReturnsCreated()
        {
            // Arrange
            var collectionId = Guid.NewGuid();
            var musicId = Guid.NewGuid();

            _collectionRepoMock
                .Setup(r => r.GetByIdAsync(collectionId))
                .ReturnsAsync(new MusicCollection { CollectionId = collectionId });

            _musicRepoMock
                .Setup(r => r.GetByIdAsync(musicId))
                .ReturnsAsync(new Music { MusicId = musicId });

            _collectionMusicRepoMock
                .Setup(r => r.ExistsAsync(collectionId, musicId))
                .ReturnsAsync(false);

            _collectionMusicRepoMock
                .Setup(r => r.AddMusicToCollectionAsync(collectionId, musicId))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.AddMusicToCollection(collectionId, musicId);

            // Assert
            var created = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(nameof(CollectionsController.GetMusicsForCollection), created.ActionName);
        }

        [Fact]
        public async Task AddMusicToCollection_OnException_Returns500()
        {
            // Arrange
            var collectionId = Guid.NewGuid();
            var musicId = Guid.NewGuid();

            _collectionRepoMock
                .Setup(r => r.GetByIdAsync(collectionId))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _controller.AddMusicToCollection(collectionId, musicId);

            // Assert
            var obj = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, obj.StatusCode);
        }

        #endregion

        #region RemoveMusicFromCollection

        [Fact]
        public async Task RemoveMusicFromCollection_CollectionNotFound_Returns404()
        {
            // Arrange
            var collectionId = Guid.NewGuid();
            var musicId = Guid.NewGuid();

            _collectionRepoMock
                .Setup(r => r.GetByIdAsync(collectionId))
                .ReturnsAsync((MusicCollection?)null);

            // Act
            var result = await _controller.RemoveMusicFromCollection(collectionId, musicId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task RemoveMusicFromCollection_MusicNotFound_Returns404()
        {
            // Arrange
            var collectionId = Guid.NewGuid();
            var musicId = Guid.NewGuid();

            _collectionRepoMock
                .Setup(r => r.GetByIdAsync(collectionId))
                .ReturnsAsync(new MusicCollection { CollectionId = collectionId });

            _musicRepoMock
                .Setup(r => r.GetByIdAsync(musicId))
                .ReturnsAsync((Music?)null);

            // Act
            var result = await _controller.RemoveMusicFromCollection(collectionId, musicId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task RemoveMusicFromCollection_AssociationNotFound_Returns404()
        {
            // Arrange
            var collectionId = Guid.NewGuid();
            var musicId = Guid.NewGuid();

            _collectionRepoMock
                .Setup(r => r.GetByIdAsync(collectionId))
                .ReturnsAsync(new MusicCollection { CollectionId = collectionId });

            _musicRepoMock
                .Setup(r => r.GetByIdAsync(musicId))
                .ReturnsAsync(new Music { MusicId = musicId });

            _collectionMusicRepoMock
                .Setup(r => r.ExistsAsync(collectionId, musicId))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.RemoveMusicFromCollection(collectionId, musicId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task RemoveMusicFromCollection_RemoveReturnsFalse_Returns500()
        {
            // Arrange
            var collectionId = Guid.NewGuid();
            var musicId = Guid.NewGuid();

            _collectionRepoMock
                .Setup(r => r.GetByIdAsync(collectionId))
                .ReturnsAsync(new MusicCollection { CollectionId = collectionId });

            _musicRepoMock
                .Setup(r => r.GetByIdAsync(musicId))
                .ReturnsAsync(new Music { MusicId = musicId });

            _collectionMusicRepoMock
                .Setup(r => r.ExistsAsync(collectionId, musicId))
                .ReturnsAsync(true);

            _collectionMusicRepoMock
                .Setup(r => r.RemoveMusicFromCollectionAsync(collectionId, musicId))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.RemoveMusicFromCollection(collectionId, musicId);

            // Assert
            var obj = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, obj.StatusCode);
        }

        [Fact]
        public async Task RemoveMusicFromCollection_Success_ReturnsNoContent()
        {
            // Arrange
            var collectionId = Guid.NewGuid();
            var musicId = Guid.NewGuid();

            _collectionRepoMock
                .Setup(r => r.GetByIdAsync(collectionId))
                .ReturnsAsync(new MusicCollection { CollectionId = collectionId });

            _musicRepoMock
                .Setup(r => r.GetByIdAsync(musicId))
                .ReturnsAsync(new Music { MusicId = musicId });

            _collectionMusicRepoMock
                .Setup(r => r.ExistsAsync(collectionId, musicId))
                .ReturnsAsync(true);

            _collectionMusicRepoMock
                .Setup(r => r.RemoveMusicFromCollectionAsync(collectionId, musicId))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.RemoveMusicFromCollection(collectionId, musicId);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task RemoveMusicFromCollection_OnException_Returns500()
        {
            // Arrange
            var collectionId = Guid.NewGuid();
            var musicId = Guid.NewGuid();

            _collectionRepoMock
                .Setup(r => r.GetByIdAsync(collectionId))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _controller.RemoveMusicFromCollection(collectionId, musicId);

            // Assert
            var obj = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, obj.StatusCode);
        }

        #endregion
    }
}
