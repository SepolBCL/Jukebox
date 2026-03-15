using System.Data;
using Microsoft.Data.SqlClient;
using Jukebox.Api.Models.Entities;
using Jukebox.Api.Repositories.Interfaces;

namespace Jukebox.Api.Repositories.Implementations
{
    /// <summary>
    /// Implementação ADO.NET para gerir a tabela Collections.
    /// </summary>
    public class CollectionRepository : ICollectionRepository
    {
        private readonly string _connectionString;

        public CollectionRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("JukeboxConnection")
                ?? throw new InvalidOperationException("Connection string 'JukeboxConnection' not found.");
        }

        #region GetAll

        /// <summary>
        /// Obtém assincronamente todas as coleções de música da base de dados.
        /// </summary>
        /// <returns>Uma tarefa que contém uma lista de todas as coleções encontradas.</returns>
        public async Task<IEnumerable<MusicCollection>> GetAllAsync()
        {
            var result = new List<MusicCollection>();

            var query = @"
                SELECT CollectionId, Title, Style, OwnerId
                FROM Collections";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                result.Add(MapCollection(reader));
            }

            return result;
        }

        #endregion

        #region GetById

        /// <summary>
        /// Obtém uma coleção específica pelo seu identificador único.
        /// </summary>
        /// <param name="id">O identificador da coleção.</param>
        /// <returns>A coleção encontrada ou null se não existir.</returns>
        public async Task<MusicCollection?> GetByIdAsync(Guid id)
        {
            MusicCollection? collection = null;

            var query = @"
                SELECT CollectionId, Title, Style, OwnerId
                FROM Collections
                WHERE CollectionId = @Id";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.Add(new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = id });

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                collection = MapCollection(reader);
            }

            return collection;
        }

        #endregion

        #region Create

        /// <summary>
        /// Cria uma nova coleção de músicas na base de dados.
        /// </summary>
        /// <param name="collection">Os dados da coleção a criar.</param>
        /// <returns>O identificador (GUID) da coleção criada.</returns>
        public async Task<Guid> CreateAsync(MusicCollection collection)
        {
            if (collection.CollectionId == Guid.Empty)
                collection.CollectionId = Guid.NewGuid();

            var query = @"
                INSERT INTO Collections (CollectionId, Title, Style, OwnerId)
                VALUES (@Id, @Title, @Style, @OwnerId);";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);

            command.Parameters.Add(new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = collection.CollectionId });
            command.Parameters.Add(new SqlParameter("@Title", SqlDbType.NVarChar, 150) { Value = collection.Title });
            command.Parameters.Add(new SqlParameter("@Style", SqlDbType.NVarChar, 100)
            {
                Value = (object?)collection.Style ?? DBNull.Value
            });
            command.Parameters.Add(new SqlParameter("@OwnerId", SqlDbType.UniqueIdentifier) { Value = collection.OwnerId });

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            return collection.CollectionId;
        }

        #endregion

        #region Update

        /// <summary>
        /// Atualiza os dados de uma coleção existente.
        /// </summary>
        /// <param name="collection">A coleção com os dados atualizados.</param>
        /// <returns>Verdadeiro se a atualização for bem-sucedida, caso contrário, falso.</returns>
        public async Task<bool> UpdateAsync(MusicCollection collection)
        {
            var query = @"
                UPDATE Collections
                SET Title = @Title,
                    Style = @Style,
                    OwnerId = @OwnerId
                WHERE CollectionId = @Id";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);

            command.Parameters.Add(new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = collection.CollectionId });
            command.Parameters.Add(new SqlParameter("@Title", SqlDbType.NVarChar, 150) { Value = collection.Title });
            command.Parameters.Add(new SqlParameter("@Style", SqlDbType.NVarChar, 100)
            {
                Value = (object?)collection.Style ?? DBNull.Value
            });
            command.Parameters.Add(new SqlParameter("@OwnerId", SqlDbType.UniqueIdentifier) { Value = collection.OwnerId });

            await connection.OpenAsync();
            var rows = await command.ExecuteNonQueryAsync();

            return rows > 0;
        }

        #endregion

        #region Delete

        /// <summary>
        /// Remove uma coleção da base de dados pelo seu identificador.
        /// </summary>
        /// <param name="id">O identificador da coleção a remover.</param>
        /// <returns>Verdadeiro se a remoção for bem-sucedida, caso contrário, falso.</returns>
        public async Task<bool> DeleteAsync(Guid id)
        {
            var query = @"DELETE FROM Collections WHERE CollectionId = @Id";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);

            command.Parameters.Add(new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = id });

            await connection.OpenAsync();
            var rows = await command.ExecuteNonQueryAsync();

            return rows > 0;
        }

        #endregion

        #region GetByOwner

        /// <summary>
        /// Obtém todas as coleções pertencentes a um determinado utilizador.
        /// </summary>
        /// <param name="ownerId">O identificador do utilizador proprietário.</param>
        /// <returns>Uma lista das coleções do utilizador.</returns>
        public async Task<IEnumerable<MusicCollection>> GetByOwnerAsync(Guid ownerId)
        {
            var result = new List<MusicCollection>();

            var query = @"
                SELECT CollectionId, Title, Style, OwnerId
                FROM Collections
                WHERE OwnerId = @OwnerId";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.Add(new SqlParameter("@OwnerId", SqlDbType.UniqueIdentifier) { Value = ownerId });

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                result.Add(MapCollection(reader));
            }

            return result;
        }

        #endregion

        #region SearchByTitle

        /// <summary>
        /// Pesquisa coleções cujo título contenha o texto fornecido (pesquisa parcial).
        /// </summary>
        /// <param name="partialTitle">Parte do título a pesquisar.</param>
        /// <returns>Uma lista de coleções que correspondem ao critério de pesquisa.</returns>
        public async Task<IEnumerable<MusicCollection>> SearchByTitleAsync(string partialTitle)
        {
            var result = new List<MusicCollection>();

            var query = @"
                SELECT CollectionId, Title, Style, OwnerId
                FROM Collections
                WHERE Title LIKE @Title";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.Add(new SqlParameter("@Title", SqlDbType.NVarChar, 150)
            {
                Value = $"%{partialTitle}%"
            });

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                result.Add(MapCollection(reader));
            }

            return result;
        }

        #endregion

        #region Helpers

        /// <summary>
        /// Mapeia os dados do leitor SQL para um objeto MusicCollection.
        /// </summary>
        private static MusicCollection MapCollection(SqlDataReader reader)
        {
            return new MusicCollection
            {
                CollectionId = reader.GetGuid(reader.GetOrdinal("CollectionId")),
                Title = reader.GetString(reader.GetOrdinal("Title")),
                Style = reader.IsDBNull(reader.GetOrdinal("Style"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Style")),
                OwnerId = reader.GetGuid(reader.GetOrdinal("OwnerId"))
            };
        }

        #endregion
    }
}