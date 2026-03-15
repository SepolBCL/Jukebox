using System.Data;
using Microsoft.Data.SqlClient;
using Jukebox.Api.Models.Entities;
using Jukebox.Api.Repositories.Interfaces;

namespace Jukebox.Api.Repositories.Implementations
{
    /// <summary>
    /// Implementação ADO.NET para gerir a tabela de junção CollectionMusics.
    /// </summary>
    public class CollectionMusicRepository : ICollectionMusicRepository
    {
        private readonly string _connectionString;

        public CollectionMusicRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("JukeboxConnection")
                ?? throw new InvalidOperationException("Connection string 'JukeboxConnection' não encontrada.");
        }

        #region GetMusicsForCollection

        /// <summary>
        /// Obtém todas as músicas associadas a uma determinada coleção.
        /// </summary>
        /// <param name="collectionId">O identificador da coleção.</param>
        /// <returns>Uma lista de músicas que pertencem à coleção.</returns>
        public async Task<IEnumerable<Music>> GetMusicsForCollectionAsync(Guid collectionId)
        {
            var result = new List<Music>();

            var query = @"
                SELECT m.MusicId, m.Title, m.Artist, m.Album, m.AudioUrl, m.ReleaseDate
                FROM Musics m
                INNER JOIN CollectionMusics cm ON cm.MusicId = m.MusicId
                WHERE cm.CollectionId = @CollectionId";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.Add(new SqlParameter("@CollectionId", SqlDbType.UniqueIdentifier) { Value = collectionId });

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                result.Add(MapMusic(reader));
            }

            return result;
        }

        #endregion

        #region AddMusicToCollection

        /// <summary>
        /// Adiciona uma música a uma coleção, verificando primeiro se a associação já existe.
        /// </summary>
        /// <param name="collectionId">O identificador da coleção.</param>
        /// <param name="musicId">O identificador da música a adicionar.</param>
        /// <returns>Verdadeiro se a música foi adicionada com sucesso; falso se já existia ou se falhou.</returns>
        public async Task<bool> AddMusicToCollectionAsync(Guid collectionId, Guid musicId)
        {
            var query = @"
                IF NOT EXISTS (
                    SELECT 1 FROM CollectionMusics 
                    WHERE CollectionId = @CollectionId AND MusicId = @MusicId
                )
                BEGIN
                    INSERT INTO CollectionMusics (CollectionId, MusicId)
                    VALUES (@CollectionId, @MusicId);
                END";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);

            command.Parameters.Add(new SqlParameter("@CollectionId", SqlDbType.UniqueIdentifier) { Value = collectionId });
            command.Parameters.Add(new SqlParameter("@MusicId", SqlDbType.UniqueIdentifier) { Value = musicId });

            await connection.OpenAsync();
            var rows = await command.ExecuteNonQueryAsync();

            // Se rows > 0, é porque houve INSERT ou execução de bloco
            return rows > 0;
        }

        #endregion

        #region RemoveMusicFromCollection

        /// <summary>
        /// Remove uma música de uma coleção específica.
        /// </summary>
        /// <param name="collectionId">O identificador da coleção.</param>
        /// <param name="musicId">O identificador da música a remover.</param>
        /// <returns>Verdadeiro se a música foi removida; falso se a associação não existia.</returns>
        public async Task<bool> RemoveMusicFromCollectionAsync(Guid collectionId, Guid musicId)
        {
            var query = @"
                DELETE FROM CollectionMusics
                WHERE CollectionId = @CollectionId AND MusicId = @MusicId";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);

            command.Parameters.Add(new SqlParameter("@CollectionId", SqlDbType.UniqueIdentifier) { Value = collectionId });
            command.Parameters.Add(new SqlParameter("@MusicId", SqlDbType.UniqueIdentifier) { Value = musicId });

            await connection.OpenAsync();
            var rows = await command.ExecuteNonQueryAsync();

            return rows > 0;
        }

        #endregion

        #region Exists

        /// <summary>
        /// Verifica se uma determinada música já se encontra associada a uma coleção.
        /// </summary>
        /// <param name="collectionId">O identificador da coleção.</param>
        /// <param name="musicId">O identificador da música.</param>
        /// <returns>Verdadeiro se a associação existir, caso contrário, falso.</returns>
        public async Task<bool> ExistsAsync(Guid collectionId, Guid musicId)
        {
            const string query = @"
                SELECT COUNT(1)
                FROM CollectionMusics
                WHERE CollectionId = @CollectionId AND MusicId = @MusicId";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);

            command.Parameters.Add(new SqlParameter("@CollectionId", SqlDbType.UniqueIdentifier) { Value = collectionId });
            command.Parameters.Add(new SqlParameter("@MusicId", SqlDbType.UniqueIdentifier) { Value = musicId });

            await connection.OpenAsync();

            object? result = await command.ExecuteScalarAsync();
            int count = result is int i ? i : Convert.ToInt32(result ?? 0);

            return count > 0;
        }

        #endregion

        #region Helpers

        /// <summary>
        /// Mapeia os dados do leitor SQL para um objeto Music.
        /// </summary>
        private static Music MapMusic(SqlDataReader reader)
        {
            return new Music
            {
                MusicId = reader.GetGuid(reader.GetOrdinal("MusicId")),
                Title = reader.GetString(reader.GetOrdinal("Title")),
                Artist = reader.IsDBNull(reader.GetOrdinal("Artist"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Artist")),
                Album = reader.IsDBNull(reader.GetOrdinal("Album"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Album")),
                AudioUrl = reader.IsDBNull(reader.GetOrdinal("AudioUrl"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("AudioUrl")),
                ReleaseDate = reader.IsDBNull(reader.GetOrdinal("ReleaseDate"))
                    ? null
                    : reader.GetDateTime(reader.GetOrdinal("ReleaseDate"))
            };
        }

        #endregion
    }
}