using GravityBackend.DTOs;
using GravityBackend.Models;

namespace GravityBackend.Services
{
    public interface IAuthService
    {
        Task<User?> RegisterAsync(RegisterDto dto);
        Task<string?> LoginAsync(LoginDto dto);
    }
}
