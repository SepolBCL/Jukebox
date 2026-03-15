using System.Data;
using Microsoft.Data.SqlClient;
using Jukebox.Api.Models.Entities;
using Jukebox.Api.Repositories.Interfaces;

namespace Jukebox.Api.Repositories.Implementations
{
    /// <summary>
    /// Implementação ADO.NET para acesso à tabela Users.
    /// </summary>
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("JukeboxConnection")
                ?? throw new InvalidOperationException("Connection string 'JukeboxConnection' não encontrada.");
        }

        #region GetAll

        /// <summary>
        /// Obtém assincronamente todos os utilizadores registados na base de dados.
        /// </summary>
        /// <returns>Uma lista de todos os utilizadores.</returns>
        public async Task<IEnumerable<User>> GetAllAsync()
        {
            var result = new List<User>();

            var query = @"
                SELECT UserId, Name, Email, PasswordHash, Role
                FROM Users";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                result.Add(MapUser(reader));
            }

            return result;
        }

        #endregion

        #region GetById

        /// <summary>
        /// Obtém um utilizador específico pelo seu identificador único.
        /// </summary>
        /// <param name="id">O identificador do utilizador.</param>
        /// <returns>O utilizador encontrado ou null se não existir.</returns>
        public async Task<User?> GetByIdAsync(Guid id)
        {
            User? user = null;

            var query = @"
                SELECT UserId, Name, Email, PasswordHash, Role
                FROM Users
                WHERE UserId = @Id";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.Add(new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = id });

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                user = MapUser(reader);
            }

            return user;
        }

        #endregion

        #region GetByEmail

        /// <summary>
        /// Obtém um utilizador específico através do seu endereço de email.
        /// </summary>
        /// <param name="email">O email do utilizador a pesquisar.</param>
        /// <returns>O utilizador encontrado ou null se não existir.</returns>
        public async Task<User?> GetByEmailAsync(string email)
        {
            User? user = null;

            var query = @"
                SELECT UserId, Name, Email, PasswordHash, Role
                FROM Users
                WHERE Email = @Email";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.Add(new SqlParameter("@Email", SqlDbType.NVarChar, 200) { Value = email });

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                user = MapUser(reader);
            }

            return user;
        }

        #endregion

        #region Create

        /// <summary>
        /// Cria um novo utilizador na base de dados.
        /// </summary>
        /// <param name="user">Os dados do utilizador a criar.</param>
        /// <returns>O identificador (GUID) do utilizador criado.</returns>
        public async Task<Guid> CreateAsync(User user)
        {
            if (user.UserId == Guid.Empty)
                user.UserId = Guid.NewGuid();

            var query = @"
                INSERT INTO Users (UserId, Name, Email, PasswordHash, Role)
                VALUES (@Id, @Name, @Email, @PasswordHash, @Role);";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);

            command.Parameters.Add(new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = user.UserId });
            command.Parameters.Add(new SqlParameter("@Name", SqlDbType.NVarChar, 100) { Value = user.Name });
            command.Parameters.Add(new SqlParameter("@Email", SqlDbType.NVarChar, 200) { Value = user.Email });
            command.Parameters.Add(new SqlParameter("@PasswordHash", SqlDbType.NVarChar, 200) { Value = user.PasswordHash });
            command.Parameters.Add(new SqlParameter("@Role", SqlDbType.NVarChar, 20) { Value = user.Role });

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            return user.UserId;
        }

        #endregion

        #region Update

        /// <summary>
        /// Atualiza os dados de um utilizador existente.
        /// </summary>
        /// <param name="user">O utilizador com os dados atualizados.</param>
        /// <returns>Verdadeiro se a atualização for bem-sucedida, caso contrário, falso.</returns>
        public async Task<bool> UpdateAsync(User user)
        {
            var query = @"
                UPDATE Users
                SET Name = @Name,
                    Email = @Email,
                    PasswordHash = @PasswordHash,
                    Role = @Role
                WHERE UserId = @Id";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);

            command.Parameters.Add(new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = user.UserId });
            command.Parameters.Add(new SqlParameter("@Name", SqlDbType.NVarChar, 100) { Value = user.Name });
            command.Parameters.Add(new SqlParameter("@Email", SqlDbType.NVarChar, 200) { Value = user.Email });
            command.Parameters.Add(new SqlParameter("@PasswordHash", SqlDbType.NVarChar, 200) { Value = user.PasswordHash });
            command.Parameters.Add(new SqlParameter("@Role", SqlDbType.NVarChar, 20) { Value = user.Role });

            await connection.OpenAsync();
            var rows = await command.ExecuteNonQueryAsync();

            return rows > 0;
        }

        #endregion

        #region Delete

        /// <summary>
        /// Remove um utilizador da base de dados pelo seu identificador.
        /// </summary>
        /// <param name="id">O identificador do utilizador a remover.</param>
        /// <returns>Verdadeiro se a remoção for bem-sucedida, caso contrário, falso.</returns>
        public async Task<bool> DeleteAsync(Guid id)
        {
            var query = @"DELETE FROM Users WHERE UserId = @Id";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);

            command.Parameters.Add(new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = id });

            await connection.OpenAsync();
            var rows = await command.ExecuteNonQueryAsync();

            return rows > 0;
        }

        #endregion

        #region Helpers

        /// <summary>
        /// Mapeia os dados do leitor SQL para um objeto User.
        /// </summary>
        private static User MapUser(SqlDataReader reader)
        {
            return new User
            {
                UserId = reader.GetGuid(reader.GetOrdinal("UserId")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                Role = reader.GetString(reader.GetOrdinal("Role"))
            };
        }

        #endregion
    }
}