using System.Data;
using Microsoft.Data.SqlClient;
using Jukebox.Api.Models.Entities;
using Jukebox.Api.Repositories.Interfaces;

namespace Jukebox.Api.Repositories.Implementations
{
    /// <summary>
    /// Implementação ADO.NET para acesso à tabela Environments.
    /// </summary>
    public class EnvironmentRepository : IEnvironmentRepository
    {
        private readonly string _connectionString;

        public EnvironmentRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("JukeboxConnection")
                ?? throw new InvalidOperationException("Connection string 'JukeboxConnection' não encontrada.");
        }

        #region GetAll

        /// <summary>
        /// Obtém assincronamente todos os ambientes inteligentes da base de dados.
        /// </summary>
        /// <returns>Uma lista de todos os ambientes existentes.</returns>
        public async Task<IEnumerable<SmartEnvironment>> GetAllAsync()
        {
            var result = new List<SmartEnvironment>();

            var query = @"
                SELECT EnvironmentId, Name, Description, City, LinkedCollectionId
                FROM Environments";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                result.Add(MapEnvironment(reader));
            }

            return result;
        }

        #endregion

        #region GetById

        /// <summary>
        /// Obtém um ambiente específico pelo seu identificador único.
        /// </summary>
        /// <param name="id">O identificador do ambiente.</param>
        /// <returns>O ambiente encontrado ou null se não existir.</returns>
        public async Task<SmartEnvironment?> GetByIdAsync(Guid id)
        {
            SmartEnvironment? env = null;

            var query = @"
                SELECT EnvironmentId, Name, Description, City, LinkedCollectionId
                FROM Environments
                WHERE EnvironmentId = @Id";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.Add(new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = id });

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                env = MapEnvironment(reader);
            }

            return env;
        }

        #endregion

        #region Create

        /// <summary>
        /// Cria um novo ambiente inteligente na base de dados.
        /// </summary>
        /// <param name="env">Os dados do ambiente a criar.</param>
        /// <returns>O identificador (GUID) do ambiente criado.</returns>
        public async Task<Guid> CreateAsync(SmartEnvironment env)
        {
            if (env.EnvironmentId == Guid.Empty)
                env.EnvironmentId = Guid.NewGuid();

            var query = @"
                INSERT INTO Environments (EnvironmentId, Name, Description, City, LinkedCollectionId)
                VALUES (@Id, @Name, @Description, @City, @LinkedCollectionId);";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);

            command.Parameters.Add(new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = env.EnvironmentId });
            command.Parameters.Add(new SqlParameter("@Name", SqlDbType.NVarChar, 100) { Value = env.Name });
            command.Parameters.Add(new SqlParameter("@Description", SqlDbType.NVarChar, 250)
            {
                Value = (object?)env.Description ?? DBNull.Value
            });
            command.Parameters.Add(new SqlParameter("@City", SqlDbType.NVarChar, 100)
            {
                Value = (object?)env.City ?? DBNull.Value
            });
            command.Parameters.Add(new SqlParameter("@LinkedCollectionId", SqlDbType.UniqueIdentifier)
            {
                Value = (object?)env.LinkedCollectionId ?? DBNull.Value
            });

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            return env.EnvironmentId;
        }

        #endregion

        #region Update

        /// <summary>
        /// Atualiza os dados de um ambiente existente.
        /// </summary>
        /// <param name="env">O ambiente com os dados atualizados.</param>
        /// <returns>Verdadeiro se a atualização for bem-sucedida, caso contrário, falso.</returns>
        public async Task<bool> UpdateAsync(SmartEnvironment env)
        {
            var query = @"
                UPDATE Environments
                SET Name = @Name,
                    Description = @Description,
                    City = @City,
                    LinkedCollectionId = @LinkedCollectionId
                WHERE EnvironmentId = @Id";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);

            command.Parameters.Add(new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = env.EnvironmentId });
            command.Parameters.Add(new SqlParameter("@Name", SqlDbType.NVarChar, 100) { Value = env.Name });
            command.Parameters.Add(new SqlParameter("@Description", SqlDbType.NVarChar, 250)
            {
                Value = (object?)env.Description ?? DBNull.Value
            });
            command.Parameters.Add(new SqlParameter("@City", SqlDbType.NVarChar, 100)
            {
                Value = (object?)env.City ?? DBNull.Value
            });
            command.Parameters.Add(new SqlParameter("@LinkedCollectionId", SqlDbType.UniqueIdentifier)
            {
                Value = (object?)env.LinkedCollectionId ?? DBNull.Value
            });

            await connection.OpenAsync();
            var rows = await command.ExecuteNonQueryAsync();

            return rows > 0;
        }

        #endregion

        #region Delete

        /// <summary>
        /// Remove um ambiente da base de dados pelo seu identificador.
        /// </summary>
        /// <param name="id">O identificador do ambiente a remover.</param>
        /// <returns>Verdadeiro se a remoção for bem-sucedida, caso contrário, falso.</returns>
        public async Task<bool> DeleteAsync(Guid id)
        {
            var query = @"DELETE FROM Environments WHERE EnvironmentId = @Id";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);

            command.Parameters.Add(new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = id });

            await connection.OpenAsync();
            var rows = await command.ExecuteNonQueryAsync();

            return rows > 0;
        }

        #endregion

        #region GetByCity

        /// <summary>
        /// Obtém todos os ambientes localizados numa cidade específica.
        /// </summary>
        /// <param name="city">O nome da cidade a pesquisar.</param>
        /// <returns>Uma lista de ambientes encontrados na cidade especificada.</returns>
        public async Task<IEnumerable<SmartEnvironment>> GetByCityAsync(string city)
        {
            var result = new List<SmartEnvironment>();

            var query = @"
                SELECT EnvironmentId, Name, Description, City, LinkedCollectionId
                FROM Environments
                WHERE City = @City";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.Add(new SqlParameter("@City", SqlDbType.NVarChar, 100) { Value = city });

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                result.Add(MapEnvironment(reader));
            }

            return result;
        }

        #endregion

        #region Helpers

        /// <summary>
        /// Mapeia os dados do leitor SQL para um objeto SmartEnvironment.
        /// </summary>
        private static SmartEnvironment MapEnvironment(SqlDataReader reader)
        {
            return new SmartEnvironment
            {
                EnvironmentId = reader.GetGuid(reader.GetOrdinal("EnvironmentId")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Description")),
                City = reader.IsDBNull(reader.GetOrdinal("City"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("City")),
                LinkedCollectionId = reader.IsDBNull(reader.GetOrdinal("LinkedCollectionId"))
                    ? null
                    : reader.GetGuid(reader.GetOrdinal("LinkedCollectionId"))
            };
        }

        #endregion
    }
}