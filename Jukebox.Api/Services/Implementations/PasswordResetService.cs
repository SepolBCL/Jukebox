using System.Data;
using System.Security.Cryptography;
using Jukebox.Api.Repositories.Interfaces;
using Jukebox.Api.Services.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Jukebox.Api.Services.Implementations
{
    public class PasswordResetService : IPasswordResetService
    {
        private readonly IUserRepository _userRepository;
        private readonly IEmailSender _emailSender;
        private readonly string _connectionString;
        private readonly IConfiguration _configuration;
        private readonly IPasswordHasher _passwordHasher;

        public PasswordResetService(
            IUserRepository userRepository,
            IEmailSender emailSender,
            IConfiguration configuration,
            IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _emailSender = emailSender;
            _configuration = configuration;
            _connectionString = configuration.GetConnectionString("JukeboxConnection")
                ?? throw new InvalidOperationException("Connection string 'JukeboxConnection' not found.");
            _passwordHasher = passwordHasher;
        }

        public async Task RequestPasswordResetAsync(string email)
        {
            // 1. Procurar utilizador pelo email
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null)
            {
                // Para não expor se o email existe ou não, termina silenciosamente
                return;
            }

            // 2. Gerar token aleatório seguro (código de recuperação)
            var token = GenerateSecureToken();

            // 3. Calcular expiração (1 hora)
            var expiresAt = DateTime.UtcNow.AddHours(1);

            // 4. Guardar na tabela PasswordResetTokens
            const string insertSql = @"
                INSERT INTO PasswordResetTokens (UserId, Token, ExpiresAt)
                VALUES (@UserId, @Token, @ExpiresAt);";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(insertSql, connection))
            {
                command.Parameters.Add(new SqlParameter("@UserId", SqlDbType.UniqueIdentifier) { Value = user.UserId });
                command.Parameters.Add(new SqlParameter("@Token", SqlDbType.NVarChar, 200) { Value = token });
                command.Parameters.Add(new SqlParameter("@ExpiresAt", SqlDbType.DateTime2) { Value = expiresAt });

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
            }

            // 5. Enviar email com o CÓDIGO (token) para o utilizador introduzir na app Android
            var subject = "Jukebox - Recuperação de password";

            var body = $@"
                <p>Olá {user.Name},</p>
                <p>Foi solicitado um pedido de recuperação de password para a sua conta Jukebox.</p>
                <p>Use o seguinte <strong>código de recuperação</strong> na aplicação <em>MusicStock</em> para definir uma nova password:</p>
                <p style=""font-size:18px;font-weight:bold;"">{token}</p>
                <p>Este código é válido por 1 hora.</p>
                <p>Se não foi você que pediu a recuperação, pode ignorar este email.</p>
            ";

            await _emailSender.SendAsync(user.Email, subject, body);
        }

        public async Task<bool> ResetPasswordAsync(string token, string newPassword)
        {
            // 1. Ler token da BD
            const string selectSql = @"
                SELECT TOP 1 UserId, ExpiresAt, Used
                FROM PasswordResetTokens
                WHERE Token = @Token
                ORDER BY ExpiresAt DESC;";

            Guid userId = Guid.Empty;
            DateTime expiresAt = DateTime.MinValue;
            bool used = true;

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(selectSql, connection))
            {
                command.Parameters.Add(new SqlParameter("@Token", SqlDbType.NVarChar, 200) { Value = token });

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    userId = reader.GetGuid(reader.GetOrdinal("UserId"));
                    expiresAt = reader.GetDateTime(reader.GetOrdinal("ExpiresAt"));
                    used = reader.GetBoolean(reader.GetOrdinal("Used"));
                }
                else
                {
                    // token não existe
                    return false;
                }
            }

            if (used || expiresAt < DateTime.UtcNow)
            {
                // token já usado ou expirado
                return false;
            }

            // 2. Atualizar password do utilizador
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) return false;

            // ALTERAÇÃO AQUI: Usa o serviço injetado em vez do método privado
            user.PasswordHash = _passwordHasher.HashPassword(newPassword);

            var updateUserResult = await _userRepository.UpdateAsync(user);
            if (!updateUserResult) return false;

            // 3. Marcar token como usado
            const string updateTokenSql = @"
                UPDATE PasswordResetTokens
                SET Used = 1
                WHERE Token = @Token;";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(updateTokenSql, connection))
            {
                command.Parameters.Add(new SqlParameter("@Token", SqlDbType.NVarChar, 200) { Value = token });

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
            }

            return true;
        }

        private static string GenerateSecureToken()
        {
            // 32 bytes => 256 bits
            var bytes = new byte[32];
            RandomNumberGenerator.Fill(bytes);
            return Convert.ToBase64String(bytes);
        }
    }
}