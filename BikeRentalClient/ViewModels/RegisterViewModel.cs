using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BikeRentalClient.Services;
using BikeRentalClient.Models.DTO;

namespace BikeRentalClient.ViewModels
{
    public partial class RegisterViewModel : ObservableObject
    {
        private readonly IAuthService _authService;

        [ObservableProperty]
        private string _login = "";

        [ObservableProperty]
        private string _email = "";

        [ObservableProperty]
        private string _password = "";

        [ObservableProperty]
        private string _confirmPassword = "";

        [ObservableProperty]
        private bool _isBusy = false;

        [ObservableProperty]
        private string _errorMessage = "";

        public RegisterViewModel(IAuthService authService)
        {
            _authService = authService;
        }

        [RelayCommand]
        private async Task RegisterAsync()
        {
            if (IsBusy) return;

            if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Заполните все поля";
                return;
            }

            if (Password != ConfirmPassword)
            {
                ErrorMessage = "Пароли не совпадают";
                return;
            }

            IsBusy = true;
            ErrorMessage = "";

            try
            {
                var result = await _authService.RegisterAsync(new RegisterRequestDto
                {
                    Login = Login,
                    Email = Email,
                    Password = Password
                });

                if (result != null && !string.IsNullOrEmpty(result.Token))
                {
                    //переходим сразу в основное приложение
                    await Shell.Current.GoToAsync("//BikesPage");
                }
                else
                {
                    ErrorMessage = "Ошибка при создании аккаунта";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Ошибка: " + ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task GoToLoginAsync()
        {
            await Shell.Current.GoToAsync("//LoginPage");
        }
    }
}