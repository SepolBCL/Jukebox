using System.Data;
using Microsoft.Data.SqlClient;
using Jukebox.Api.Models.Entities;
using Jukebox.Api.Repositories.Interfaces;

namespace Jukebox.Api.Repositories.Implementations
{
    /// <summary>
    /// Implementação ADO.NET para acesso à tabela MusicExternalMetadata.
    /// </summary>
    public class MusicExternalMetadataRepository : IMusicExternalMetadataRepository
    {
        private readonly string _connectionString;

        public MusicExternalMetadataRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("JukeboxConnection")
                ?? throw new InvalidOperationException("Connection string 'JukeboxConnection' não encontrada.");
        }

        #region GetByMusicId

        /// <summary>
        /// Obtém os metadados externos associados a uma música específica.
        /// </summary>
        /// <param name="musicId">O identificador único da música.</param>
        /// <returns>Os metadados externos encontrados ou null se não existirem.</returns>
        public async Task<MusicExternalMetadata?> GetByMusicIdAsync(Guid musicId)
        {
            MusicExternalMetadata? metadata = null;

            var query = @"
                SELECT MusicId, ExternalId, Provider, Genre, ImageUrl, PreviewUrl
                FROM MusicExternalMetadata
                WHERE MusicId = @MusicId";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.Add(new SqlParameter("@MusicId", SqlDbType.UniqueIdentifier) { Value = musicId });

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                metadata = MapMetadata(reader);
            }

            return metadata;
        }

        #endregion

        #region Helpers

        /// <summary>
        /// Mapeia os dados do leitor SQL para um objeto MusicExternalMetadata.
        /// </summary>
        private static MusicExternalMetadata MapMetadata(SqlDataReader reader)
        {
            return new MusicExternalMetadata
            {
                MusicId = reader.GetGuid(reader.GetOrdinal("MusicId")),
                ExternalId = reader.IsDBNull(reader.GetOrdinal("ExternalId"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("ExternalId")),
                Provider = reader.IsDBNull(reader.GetOrdinal("Provider"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Provider")),
                Genre = reader.IsDBNull(reader.GetOrdinal("Genre"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Genre")),
                ImageUrl = reader.IsDBNull(reader.GetOrdinal("ImageUrl"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("ImageUrl")),
                PreviewUrl = reader.IsDBNull(reader.GetOrdinal("PreviewUrl"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("PreviewUrl"))
            };
        }

        #endregion
    }
}