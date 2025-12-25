using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BikeRentalClient.Models.DTO;
using BikeRentalClient.Services;

namespace BikeRentalClient.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly IAuthService _authService;

        [ObservableProperty]
        private string _login = "";

        [ObservableProperty]
        private string _password = "";

        [ObservableProperty]
        private bool _isBusy = false;

        [ObservableProperty]
        private string _errorMessage = "";

        public LoginViewModel(IAuthService authService)
        {
            _authService = authService;
        }

        [RelayCommand]
        private async Task LoginAsync()
        {
            if (IsBusy) return;

            if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Заполните все поля";
                return;
            }

            IsBusy = true;
            ErrorMessage = "";

            try
            {
                var loginDto = new LoginRequestDto
                {
                    Login = Login,
                    Password = Password
                };

                var result = await _authService.LoginAsync(loginDto);

                if (result != null && !string.IsNullOrEmpty(result.Token))
                {
                    // --- ВАЖНОЕ ИСПРАВЛЕНИЕ ТУТ ---
                    // Прежде чем перейти на страницу, уведомляем Shell об изменении роли
                    if (Shell.Current is AppShell mainShell)
                    {
                        await mainShell.UpdateAdminStatus();
                    }

                    // Теперь переходим
                    await Shell.Current.GoToAsync("//BikesPage");

                    // Очищаем поля
                    Login = "";
                    Password = "";
                }
                else
                {
                    ErrorMessage = "Ошибка входа";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task GoToRegisterAsync()
        {
            await Shell.Current.GoToAsync("//RegisterPage");
        }
    }
}