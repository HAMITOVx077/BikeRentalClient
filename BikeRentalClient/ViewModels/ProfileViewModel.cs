using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BikeRentalClient.Services;

namespace BikeRentalClient.ViewModels
{
    public partial class ProfileViewModel : ObservableObject
    {
        private readonly IAuthService _authService;

        [ObservableProperty]
        private string _userName = "";

        [ObservableProperty]
        private string _userEmail = "";

        [ObservableProperty]
        private string _userRole = "";

        [ObservableProperty]
        private int _userId = 0;

        [ObservableProperty]
        private bool _isLoading = false;

        public ProfileViewModel(IAuthService authService)
        {
            _authService = authService;
        }

        [RelayCommand]
        private async Task LoadProfileAsync()
        {
            IsLoading = true;

            try
            {
                //получаем данные из SecureStorage
                var userName = await SecureStorage.Default.GetAsync("user_name");
                var userRole = await SecureStorage.Default.GetAsync("user_role");
                var userEmail = await SecureStorage.Default.GetAsync("user_email");

                UserName = userName ?? "Неизвестно";
                UserRole = userRole ?? "Пользователь";
                UserEmail = userEmail ?? "Не указан";

                //получаем ID
                UserId = await _authService.GetUserId();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки профиля: {ex.Message}");
                UserName = "Ошибка загрузки";
                UserRole = "Ошибка";
                UserEmail = "Ошибка";
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private async Task LogoutAsync()
        {
            //очищаем токен
            await _authService.LogoutAsync();
            //возвращаемся на страницу логина
            await Shell.Current.GoToAsync("//LoginPage");
        }
    }
}