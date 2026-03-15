using System.Data;
using Microsoft.Data.SqlClient;
using Jukebox.Api.Models.Entities;
using Jukebox.Api.Repositories.Interfaces;

namespace Jukebox.Api.Repositories.Implementations
{
    /// <summary>
    /// Implementação ADO.NET para acesso à tabela Musics.
    /// </summary>
    public class MusicRepository : IMusicRepository
    {
        private readonly string _connectionString;

        public MusicRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("JukeboxConnection")
                ?? throw new InvalidOperationException("Connection string 'JukeboxConnection' não encontrada.");
        }

        #region GetAll

        /// <summary>
        /// Obtém assincronamente todas as músicas da base de dados.
        /// </summary>
        /// <returns>Uma lista de todas as músicas existentes.</returns>
        public async Task<IEnumerable<Music>> GetAllAsync()
        {
            var result = new List<Music>();

            var query = @"
                SELECT MusicId, Title, Artist, Album, AudioUrl, ReleaseDate
                FROM Musics";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var music = MapMusic(reader);
                result.Add(music);
            }

            return result;
        }

        #endregion

        #region GetById

        /// <summary>
        /// Obtém uma música específica pelo seu identificador único.
        /// </summary>
        /// <param name="id">O identificador da música.</param>
        /// <returns>A música encontrada ou null se não existir.</returns>
        public async Task<Music?> GetByIdAsync(Guid id)
        {
            Music? music = null;

            var query = @"
                SELECT MusicId, Title, Artist, Album, AudioUrl, ReleaseDate
                FROM Musics
                WHERE MusicId = @Id";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.Add(new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = id });

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                music = MapMusic(reader);
            }

            return music;
        }

        #endregion

        #region Create

        /// <summary>
        /// Cria uma nova entrada de música na base de dados.
        /// </summary>
        /// <param name="music">Os dados da música a criar.</param>
        /// <returns>O identificador (GUID) da música criada.</returns>
        public async Task<Guid> CreateAsync(Music music)
        {
            if (music.MusicId == Guid.Empty)
                music.MusicId = Guid.NewGuid();

            var query = @"
                INSERT INTO Musics (MusicId, Title, Artist, Album, AudioUrl, ReleaseDate)
                VALUES (@Id, @Title, @Artist, @Album, @AudioUrl, @ReleaseDate);";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);

            command.Parameters.Add(new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = music.MusicId });
            command.Parameters.Add(new SqlParameter("@Title", SqlDbType.NVarChar, 200) { Value = music.Title });
            command.Parameters.Add(new SqlParameter("@Artist", SqlDbType.NVarChar, 150)
            {
                Value = (object?)music.Artist ?? DBNull.Value
            });
            command.Parameters.Add(new SqlParameter("@Album", SqlDbType.NVarChar, 150)
            {
                Value = (object?)music.Album ?? DBNull.Value
            });
            command.Parameters.Add(new SqlParameter("@AudioUrl", SqlDbType.NVarChar, 500)
            {
                Value = (object?)music.AudioUrl ?? DBNull.Value
            });
            command.Parameters.Add(new SqlParameter("@ReleaseDate", SqlDbType.Date)
            {
                Value = (object?)music.ReleaseDate ?? DBNull.Value
            });

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            return music.MusicId;
        }

        #endregion

        #region Update

        /// <summary>
        /// Atualiza os dados de uma música existente.
        /// </summary>
        /// <param name="music">A música com os dados atualizados.</param>
        /// <returns>Verdadeiro se a atualização for bem-sucedida, caso contrário, falso.</returns>
        public async Task<bool> UpdateAsync(Music music)
        {
            var query = @"
                UPDATE Musics
                SET Title = @Title,
                    Artist = @Artist,
                    Album = @Album,
                    AudioUrl = @AudioUrl,
                    ReleaseDate = @ReleaseDate
                WHERE MusicId = @Id";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);

            command.Parameters.Add(new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = music.MusicId });
            command.Parameters.Add(new SqlParameter("@Title", SqlDbType.NVarChar, 200) { Value = music.Title });
            command.Parameters.Add(new SqlParameter("@Artist", SqlDbType.NVarChar, 150)
            {
                Value = (object?)music.Artist ?? DBNull.Value
            });
            command.Parameters.Add(new SqlParameter("@Album", SqlDbType.NVarChar, 150)
            {
                Value = (object?)music.Album ?? DBNull.Value
            });
            command.Parameters.Add(new SqlParameter("@AudioUrl", SqlDbType.NVarChar, 500)
            {
                Value = (object?)music.AudioUrl ?? DBNull.Value
            });
            command.Parameters.Add(new SqlParameter("@ReleaseDate", SqlDbType.Date)
            {
                Value = (object?)music.ReleaseDate ?? DBNull.Value
            });

            await connection.OpenAsync();
            var rows = await command.ExecuteNonQueryAsync();

            return rows > 0;
        }

        #endregion

        #region Delete

        /// <summary>
        /// Remove uma música da base de dados pelo seu identificador.
        /// </summary>
        /// <param name="id">O identificador da música a remover.</param>
        /// <returns>Verdadeiro se a remoção for bem-sucedida, caso contrário, falso.</returns>
        public async Task<bool> DeleteAsync(Guid id)
        {
            var query = @"DELETE FROM Musics WHERE MusicId = @Id";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);

            command.Parameters.Add(new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = id });

            await connection.OpenAsync();
            var rows = await command.ExecuteNonQueryAsync();

            return rows > 0;
        }

        #endregion

        #region GetByArtist

        /// <summary>
        /// Obtém todas as músicas de um determinado artista.
        /// </summary>
        /// <param name="artist">O nome do artista.</param>
        /// <returns>Uma lista de músicas do artista especificado.</returns>
        public async Task<IEnumerable<Music>> GetByArtistAsync(string artist)
        {
            var result = new List<Music>();

            var query = @"
                SELECT MusicId, Title, Artist, Album, AudioUrl, ReleaseDate
                FROM Musics
                WHERE Artist = @Artist";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.Add(new SqlParameter("@Artist", SqlDbType.NVarChar, 150) { Value = artist });

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var music = MapMusic(reader);
                result.Add(music);
            }

            return result;
        }

        #endregion

        #region SearchByTitle

        /// <summary>
        /// Pesquisa músicas cujo título contenha o texto fornecido (pesquisa parcial).
        /// </summary>
        /// <param name="partialTitle">Parte do título a pesquisar.</param>
        /// <returns>Uma lista de músicas encontradas.</returns>
        public async Task<IEnumerable<Music>> SearchByTitleAsync(string partialTitle)
        {
            var result = new List<Music>();

            var query = @"
                SELECT MusicId, Title, Artist, Album, AudioUrl, ReleaseDate
                FROM Musics
                WHERE Title LIKE @Title";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.Add(new SqlParameter("@Title", SqlDbType.NVarChar, 200)
            {
                Value = $"%{partialTitle}%"
            });

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var music = MapMusic(reader);
                result.Add(music);
            }

            return result;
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