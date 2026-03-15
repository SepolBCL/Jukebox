using System;
using System.Threading.Tasks;

namespace Jukebox.Api.Services.Interfaces
{
    public interface IPasswordResetService
    {
        Task RequestPasswordResetAsync(string email);
        Task<bool> ResetPasswordAsync(string token, string newPassword);
    }
}
