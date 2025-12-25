using BikeRentalClient.Models.DTO;

namespace BikeRentalClient.Services
{
    public class AuthService : IAuthService
    {
        private readonly IApiService _apiService;
        private readonly string _authUrl = $"{AppSettings.ApiUrl}/auth";

        public AuthService(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto loginDto)
        {
            var response = await _apiService.PostAsync<AuthResponseDto>($"{_authUrl}/login", loginDto);
            await SaveAuthData(response);
            return response;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto registerDto)
        {
            var response = await _apiService.PostAsync<AuthResponseDto>($"{_authUrl}/register", registerDto);
            await SaveAuthData(response);
            return response;
        }

        public async Task<int> GetUserId()
        {
            try
            {
                var idStr = await SecureStorage.Default.GetAsync("user_id");
                return int.TryParse(idStr, out int id) ? id : 0;
            }
            catch { return 0; }
        }

        private async Task SaveAuthData(AuthResponseDto response)
        {
            if (response != null && !string.IsNullOrEmpty(response.Token))
            {
                await SecureStorage.Default.SetAsync("auth_token", response.Token);
                await SecureStorage.Default.SetAsync("user_id", response.UserId.ToString());
                await SecureStorage.Default.SetAsync("user_name", response.Username ?? "");
                await SecureStorage.Default.SetAsync("user_email", response.Email ?? "");
                await SecureStorage.Default.SetAsync("user_role", response.Role ?? "User");
            }
        }

        public void Logout()
        {
            SecureStorage.Default.RemoveAll();
        }

        public async Task LogoutAsync()
        {
            Logout();
            if (Shell.Current != null)
            {
                await Shell.Current.GoToAsync("//LoginPage");
            }
        }

        public async Task<bool> IsAuthenticatedAsync()
        {
            var token = await SecureStorage.Default.GetAsync("auth_token");
            return !string.IsNullOrEmpty(token);
        }
    }
}