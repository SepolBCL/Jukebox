
using System.Data;
using Microsoft.Data.SqlClient;
using Jukebox.Api.Models.Entities;
using Jukebox.Api.Repositories.Interfaces;

namespace Jukebox.Api.Repositories.Implementations
{
    /// <summary>
    /// Implementação ADO.NET para acesso à tabela SensorReadings.
    /// </summary>
    public class SensorReadingRepository : ISensorReadingRepository
    {
        private readonly string _connectionString;

        public SensorReadingRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("JukeboxConnection")
                ?? throw new InvalidOperationException("Connection string 'JukeboxConnection' não encontrada.");
        }

        #region GetAll

        /// <summary>
        /// Obtém assincronamente todas as leituras de sensores registadas na base de dados.
        /// </summary>
        /// <returns>Uma lista completa de todas as leituras de sensores.</returns>
        public async Task<IEnumerable<SensorReading>> GetAllAsync()
        {
            var result = new List<SensorReading>();

            var query = @"
                SELECT ReadingId, EnvironmentId, Timestamp, Temperature, Humidity, Light
                FROM SensorReadings";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                result.Add(MapReading(reader));
            }

            return result;
        }

        #endregion

        #region GetById

        /// <summary>
        /// Obtém uma leitura de sensor específica pelo seu identificador único.
        /// </summary>
        /// <param name="id">O identificador da leitura (long).</param>
        /// <returns>A leitura encontrada ou null se não existir.</returns>
        public async Task<SensorReading?> GetByIdAsync(long id)
        {
            SensorReading? reading = null;

            var query = @"
                SELECT ReadingId, EnvironmentId, Timestamp, Temperature, Humidity, Light
                FROM SensorReadings
                WHERE ReadingId = @Id";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt) { Value = id });

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                reading = MapReading(reader);
            }

            return reading;
        }

        #endregion

        #region GetByEnvironment

        /// <summary>
        /// Obtém todas as leituras associadas a um ambiente específico, ordenadas da mais recente para a mais antiga.
        /// </summary>
        /// <param name="environmentId">O identificador do ambiente.</param>
        /// <returns>Uma lista de leituras do ambiente especificado.</returns>
        public async Task<IEnumerable<SensorReading>> GetByEnvironmentAsync(Guid environmentId)
        {
            var result = new List<SensorReading>();

            var query = @"
                SELECT ReadingId, EnvironmentId, Timestamp, Temperature, Humidity, Light
                FROM SensorReadings
                WHERE EnvironmentId = @EnvironmentId
                ORDER BY Timestamp DESC";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.Add(new SqlParameter("@EnvironmentId", SqlDbType.UniqueIdentifier) { Value = environmentId });

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                result.Add(MapReading(reader));
            }

            return result;
        }

        #endregion

        #region GetLatestForEnvironment

        /// <summary>
        /// Obtém as leituras mais recentes de um ambiente, limitadas a uma quantidade específica.
        /// </summary>
        /// <param name="environmentId">O identificador do ambiente.</param>
        /// <param name="count">O número máximo de leituras a devolver.</param>
        /// <returns>Uma lista das leituras mais recentes.</returns>
        public async Task<IEnumerable<SensorReading>> GetLatestForEnvironmentAsync(Guid environmentId, int count)
        {
            var result = new List<SensorReading>();

            var query = @"
                SELECT TOP (@Count) ReadingId, EnvironmentId, Timestamp, Temperature, Humidity, Light
                FROM SensorReadings
                WHERE EnvironmentId = @EnvironmentId
                ORDER BY Timestamp DESC";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.Add(new SqlParameter("@EnvironmentId", SqlDbType.UniqueIdentifier) { Value = environmentId });
            command.Parameters.Add(new SqlParameter("@Count", SqlDbType.Int) { Value = count });

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                result.Add(MapReading(reader));
            }

            return result;
        }

        #endregion

        #region Create

        /// <summary>
        /// Regista uma nova leitura de sensor na base de dados.
        /// </summary>
        /// <remarks>
        /// Se a data/hora (Timestamp) não for fornecida, será utilizada a hora atual UTC.
        /// </remarks>
        /// <param name="reading">Os dados da leitura a criar.</param>
        /// <returns>O identificador gerado para a nova leitura.</returns>
        public async Task<long> CreateAsync(SensorReading reading)
        {
            // Se o cliente não enviar Timestamp, usamos DateTime.UtcNow
            if (reading.Timestamp == default)
                reading.Timestamp = DateTime.UtcNow;

            var query = @"
                INSERT INTO SensorReadings (EnvironmentId, Timestamp, Temperature, Humidity, Light)
                VALUES (@EnvironmentId, @Timestamp, @Temperature, @Humidity, @Light);
                SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);

            command.Parameters.Add(new SqlParameter("@EnvironmentId", SqlDbType.UniqueIdentifier) { Value = reading.EnvironmentId });
            command.Parameters.Add(new SqlParameter("@Timestamp", SqlDbType.DateTime2) { Value = reading.Timestamp });
            command.Parameters.Add(new SqlParameter("@Temperature", SqlDbType.Decimal)
            {
                Value = (object?)reading.Temperature ?? DBNull.Value
            });
            command.Parameters.Add(new SqlParameter("@Humidity", SqlDbType.Decimal)
            {
                Value = (object?)reading.Humidity ?? DBNull.Value
            });
            command.Parameters.Add(new SqlParameter("@Light", SqlDbType.Decimal)
            {
                Value = (object?)reading.Light ?? DBNull.Value
            });

            await connection.OpenAsync();
            var result = await command.ExecuteScalarAsync();

            var newId = Convert.ToInt64(result);
            reading.ReadingId = newId;

            return newId;
        }

        #endregion

        #region Update

        /// <summary>
        /// Atualiza os dados de uma leitura de sensor existente.
        /// </summary>
        /// <param name="reading">A leitura com os dados atualizados.</param>
        /// <returns>Verdadeiro se a atualização for bem-sucedida, caso contrário, falso.</returns>
        public async Task<bool> UpdateAsync(SensorReading reading)
        {
            var query = @"
                UPDATE SensorReadings
                SET EnvironmentId = @EnvironmentId,
                    Timestamp = @Timestamp,
                    Temperature = @Temperature,
                    Humidity = @Humidity,
                    Light = @Light
                WHERE ReadingId = @Id";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);

            command.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt) { Value = reading.ReadingId });
            command.Parameters.Add(new SqlParameter("@EnvironmentId", SqlDbType.UniqueIdentifier) { Value = reading.EnvironmentId });
            command.Parameters.Add(new SqlParameter("@Timestamp", SqlDbType.DateTime2) { Value = reading.Timestamp });
            command.Parameters.Add(new SqlParameter("@Temperature", SqlDbType.Decimal)
            {
                Value = (object?)reading.Temperature ?? DBNull.Value
            });
            command.Parameters.Add(new SqlParameter("@Humidity", SqlDbType.Decimal)
            {
                Value = (object?)reading.Humidity ?? DBNull.Value
            });
            command.Parameters.Add(new SqlParameter("@Light", SqlDbType.Decimal)
            {
                Value = (object?)reading.Light ?? DBNull.Value
            });

            await connection.OpenAsync();
            var rows = await command.ExecuteNonQueryAsync();

            return rows > 0;
        }

        #endregion

        #region Delete

        /// <summary>
        /// Remove uma leitura de sensor da base de dados pelo seu identificador.
        /// </summary>
        /// <param name="id">O identificador da leitura a remover.</param>
        /// <returns>Verdadeiro se a remoção for bem-sucedida, caso contrário, falso.</returns>
        public async Task<bool> DeleteAsync(long id)
        {
            var query = @"DELETE FROM SensorReadings WHERE ReadingId = @Id";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);

            command.Parameters.Add(new SqlParameter("@Id", SqlDbType.BigInt) { Value = id });

            await connection.OpenAsync();
            var rows = await command.ExecuteNonQueryAsync();

            return rows > 0;
        }

        #endregion

        #region Helpers

        /// <summary>
        /// Mapeia os dados do leitor SQL para um objeto SensorReading.
        /// </summary>
        private static SensorReading MapReading(SqlDataReader reader)
        {
            return new SensorReading
            {
                ReadingId = reader.GetInt64(reader.GetOrdinal("ReadingId")),
                EnvironmentId = reader.GetGuid(reader.GetOrdinal("EnvironmentId")),
                Timestamp = reader.GetDateTime(reader.GetOrdinal("Timestamp")),
                Temperature = reader.IsDBNull(reader.GetOrdinal("Temperature"))
                    ? null
                    : reader.GetDecimal(reader.GetOrdinal("Temperature")),
                Humidity = reader.IsDBNull(reader.GetOrdinal("Humidity"))
                    ? null
                    : reader.GetDecimal(reader.GetOrdinal("Humidity")),
                Light = reader.IsDBNull(reader.GetOrdinal("Light"))
                    ? null
                    : reader.GetDecimal(reader.GetOrdinal("Light"))
            };
        }

        #endregion
    }
}