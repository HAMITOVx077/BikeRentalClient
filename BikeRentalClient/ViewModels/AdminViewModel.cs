using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BikeRentalClient.Models;
using BikeRentalClient.Services;
using System.Collections.ObjectModel;

namespace BikeRentalClient.ViewModels
{
    public partial class AdminViewModel : ObservableObject
    {
        private readonly IApiService _apiService;

        [ObservableProperty] private bool _isLoading;
        [ObservableProperty] private ObservableCollection<Bike> _bikes = new();
        [ObservableProperty] private ObservableCollection<Rental> _activeRentals = new();

        //поля для создания нового велосипеда
        [ObservableProperty] private string _newModelName;
        [ObservableProperty] private decimal _newPrice;

        public AdminViewModel(IApiService apiService)
        {
            _apiService = apiService;
        }

        [RelayCommand]
        public async Task LoadDataAsync()
        {
            IsLoading = true;
            try
            {
                var bikes = await _apiService.GetBikesAsync();
                var rentals = await _apiService.GetAllRentalsAsync();

                Bikes = new ObservableCollection<Bike>(bikes);
                ActiveRentals = new ObservableCollection<Rental>(rentals.Where(r => r.RentalStatusId == 1));
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Детали ошибки", ex.Message, "OK");
            }
            finally { IsLoading = false; }
        }

        [RelayCommand]
        async Task AddBikeAsync()
        {
            if (string.IsNullOrWhiteSpace(NewModelName) || NewPrice <= 0)
            {
                await Shell.Current.DisplayAlert("Внимание", "Заполните модель и цену", "OK");
                return;
            }

            var bike = new Bike { Model = NewModelName, PricePerHour = NewPrice, IsAvailable = true };

            IsLoading = true;
            var success = await _apiService.CreateBikeAsync(bike);

            if (success)
            {
                await Shell.Current.DisplayAlert("Успех", $"Велосипед {NewModelName} добавлен", "OK");
                NewModelName = string.Empty;
                NewPrice = 0;
                await LoadDataAsync(); //Обновляем список
            }
            else
            {
                await Shell.Current.DisplayAlert("Ошибка", "Не удалось создать велосипед", "OK");
            }
            IsLoading = false;
        }

        [RelayCommand]
        async Task DeleteBikeAsync(int id)
        {
            if (await _apiService.DeleteBikeAsync(id))
            {
                var target = Bikes.FirstOrDefault(b => b.Id == id);
                if (target != null) Bikes.Remove(target);
            }
        }

        [RelayCommand]
        async Task StopRentalAsync(int id)
        {
            if (await _apiService.CompleteRentalAsync(id))
            {
                await LoadDataAsync(); //перезагружаем, чтобы обновить статусы и доступность
            }
        }
    }
}