using BikeRentalClient.Models.DTO;

namespace BikeRentalClient.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> LoginAsync(LoginRequestDto loginDto);
        Task<AuthResponseDto> RegisterAsync(RegisterRequestDto registerDto);
        void Logout();
        Task LogoutAsync();
        Task<bool> IsAuthenticatedAsync();
        Task<int> GetUserId();
    }
}