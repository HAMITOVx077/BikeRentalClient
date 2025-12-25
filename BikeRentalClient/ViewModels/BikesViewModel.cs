using BikeRentalClient.Models;
using BikeRentalClient.Models.DTO;
using BikeRentalClient.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BikeRentalClient.ViewModels
{
    public partial class BikesViewModel : ObservableObject
    {
        private readonly IBikeService _bikeService;
        private readonly IRentalService _rentalService;
        private readonly IAuthService _authService;

        [ObservableProperty]
        private ObservableCollection<Bike> _bikes = new();

        [ObservableProperty]
        private bool _isLoading = false;

        [ObservableProperty]
        private string _errorMessage = "";

        [ObservableProperty]
        private bool _showOnlyAvailable = true;

        public BikesViewModel(IBikeService bikeService, IRentalService rentalService, IAuthService authService)
        {
            _bikeService = bikeService;
            _rentalService = rentalService;
            _authService = authService;
        }

        [RelayCommand]
        private async Task LoadBikesAsync()
        {
            IsLoading = true;
            ErrorMessage = "";

            try
            {
                List<Bike> bikes;

                if (ShowOnlyAvailable)
                    bikes = await _bikeService.GetAvailableBikesAsync();
                else
                    bikes = await _bikeService.GetAllBikesAsync();

                Bikes = new ObservableCollection<Bike>(bikes);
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
        private async Task RentBikeAsync(int bikeId)
        {
            if (IsLoading) return;

            try
            {
                var userId = await _authService.GetUserId();
                if (userId == 0)
                {
                    ErrorMessage = "Необходимо войти в систему";
                    return;
                }

                var rentalDto = new CreateRentalDTO
                {
                    BikeId = bikeId,
                    UserId = userId,
                    RentalStatusId = 1
                };

                await _rentalService.CreateRentalAsync(rentalDto);

                //обновляем список
                await LoadBikesAsync();

                await Application.Current.MainPage.DisplayAlert("Успех", "Велосипед арендован!", "OK");
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Ошибка", ex.Message, "OK");
            }
        }
    }
}
