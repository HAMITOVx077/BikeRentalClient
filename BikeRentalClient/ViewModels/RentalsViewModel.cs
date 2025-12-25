using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BikeRentalClient.Models;
using BikeRentalClient.Services;
using System.Collections.ObjectModel;

namespace BikeRentalClient.ViewModels
{
    public partial class RentalsViewModel : ObservableObject
    {
        private readonly IRentalService _rentalService;

        [ObservableProperty]
        private ObservableCollection<Rental> _rentals = new();

        [ObservableProperty]
        private bool _isLoading = false;

        [ObservableProperty]
        private string _errorMessage = "";

        public RentalsViewModel(IRentalService rentalService)
        {
            _rentalService = rentalService;
        }

        [RelayCommand]
        private async Task LoadMyRentalsAsync()
        {
            IsLoading = true;
            ErrorMessage = "";

            try
            {
                var myRentals = await _rentalService.GetMyRentalsAsync();
                Rentals = new ObservableCollection<Rental>(myRentals);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private async Task CompleteRentalAsync(int rentalId)
        {
            try
            {
                //показываем диалог подтверждения
                bool confirm = await Application.Current.MainPage.DisplayAlert(
                    "Завершить аренду",
                    "Вы уверены, что хотите завершить аренду? Будет рассчитана стоимость.",
                    "Да", "Нет");

                if (!confirm) return;

                //завершаем аренду на сервере
                decimal totalCost = await _rentalService.CompleteRentalAsync(rentalId);

                //показываем результат
                await Application.Current.MainPage.DisplayAlert(
                    "Аренда завершена",
                    $"Стоимость аренды: {totalCost:C}\n\nАренда успешно завершена.",
                    "OK");

                //обновляем список аренд
                await LoadMyRentalsAsync();

            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Ошибка",
                    $"Не удалось завершить аренду: {ex.Message}",
                    "OK");
            }
        }
    }
}