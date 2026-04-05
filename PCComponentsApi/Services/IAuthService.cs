using PCComponentsApi.Models;

namespace PCComponentsApi.Services;

public interface IAuthService
{
    Task<TokenResponse> RegisterAsync(RegisterRequest request);
    Task<TokenResponse> LoginAsync(LoginRequest request);
    Task<bool> ValidateTokenAsync(string token);
}
