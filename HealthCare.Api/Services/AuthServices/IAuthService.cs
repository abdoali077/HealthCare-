using HealthCare.Api.DTOs.AuthDTOs;

namespace HealthCare.Api.Services.AuthServices
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterDTO dto);
        Task<TokenResponseDTO> LoginAsync(LoginDTO dto);
        Task ConfirmEmailAsync(EmailConfirmationDTO dto);
        Task<TokenResponseDTO> RefreshTokenAsync(string token);
        Task RevokeRefreshTokenAsync(string refreshToken);

    }
}
