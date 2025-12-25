using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BikeRentalClient.Models;
using BikeRentalClient.Models.DTO;

namespace BikeRentalClient.Services
{
    public class BikeService : IBikeService
    {
        private readonly IApiService _apiService;

        public BikeService(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<List<Bike>> GetAllBikesAsync()
        {
            try
            {
                var bikeDtos = await _apiService.GetAsync<List<BikeDTO>>($"{AppSettings.ApiUrl}/bikes");
                return bikeDtos.Select(dto => new Bike
                {
                    Id = dto.Id,
                    Model = dto.Model,
                    IsAvailable = dto.IsAvailable,
                    PricePerHour = dto.PricePerHour,
                    CreatedAt = dto.CreatedAt
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении велосипедов: {ex.Message}");
            }
        }

        public async Task<List<Bike>> GetAvailableBikesAsync()
        {
            try
            {
                var bikeDtos = await _apiService.GetAsync<List<BikeDTO>>($"{AppSettings.ApiUrl}/bikes/available");
                return bikeDtos.Select(dto => new Bike
                {
                    Id = dto.Id,
                    Model = dto.Model,
                    IsAvailable = dto.IsAvailable,
                    PricePerHour = dto.PricePerHour,
                    CreatedAt = dto.CreatedAt
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении доступных велосипедов: {ex.Message}");
            }
        }

        public async Task<Bike> GetBikeByIdAsync(int id)
        {
            try
            {
                var bikeDto = await _apiService.GetAsync<BikeDTO>($"{AppSettings.ApiUrl}/bikes/{id}");
                return new Bike
                {
                    Id = bikeDto.Id,
                    Model = bikeDto.Model,
                    IsAvailable = bikeDto.IsAvailable,
                    PricePerHour = bikeDto.PricePerHour,
                    CreatedAt = bikeDto.CreatedAt
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении велосипеда: {ex.Message}");
            }
        }

        public async Task<Bike> CreateBikeAsync(CreateBikeDTO request)
        {
            try
            {
                var bikeDto = await _apiService.PostAsync<BikeDTO>($"{AppSettings.ApiUrl}/bikes", request);
                return new Bike
                {
                    Id = bikeDto.Id,
                    Model = bikeDto.Model,
                    IsAvailable = bikeDto.IsAvailable,
                    PricePerHour = bikeDto.PricePerHour,
                    CreatedAt = bikeDto.CreatedAt
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при создании велосипеда: {ex.Message}");
            }
        }

        public async Task<Bike> UpdateBikeAsync(int id, UpdateBikeDTO request)
        {
            try
            {
                var bikeDto = await _apiService.PutAsync<BikeDTO>($"{AppSettings.ApiUrl}/bikes/{id}", request);
                return new Bike
                {
                    Id = bikeDto.Id,
                    Model = bikeDto.Model,
                    IsAvailable = bikeDto.IsAvailable,
                    PricePerHour = bikeDto.PricePerHour,
                    CreatedAt = bikeDto.CreatedAt
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при обновлении велосипеда: {ex.Message}");
            }
        }

        public async Task<bool> DeleteBikeAsync(int id)
        {
            try
            {
                return await _apiService.DeleteAsync($"{AppSettings.ApiUrl}/bikes/{id}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при удалении велосипеда: {ex.Message}");
            }
        }
    }
}
