using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BikeRentalClient.Models;
using BikeRentalClient.Models.DTO;

namespace BikeRentalClient.Services
{
    public class RentalService : IRentalService
    {
        private readonly IApiService _apiService;
        private readonly IAuthService _authService;

        public RentalService(IApiService apiService, IAuthService authService)
        {
            _apiService = apiService;
            _authService = authService;
        }

        public async Task<List<Rental>> GetAllRentalsAsync()
        {
            try
            {
                var rentalDtos = await _apiService.GetAsync<List<RentalDTO>>($"{AppSettings.ApiUrl}/rentals");
                return MapRentalDtosToRentals(rentalDtos);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении аренд: {ex.Message}");
            }
        }

        public async Task<List<Rental>> GetMyRentalsAsync()
        {
            try
            {
                //Получаем ID текущего пользователя
                var userId = await _authService.GetUserId();
                if (userId == 0)
                {
                    throw new Exception("Пользователь не авторизован");
                }

                //Вызываем API endpoint для аренд пользователя
                var rentalDtos = await _apiService.GetAsync<List<RentalDTO>>(
                    $"{AppSettings.ApiUrl}/rentals/user/{userId}");

                return MapRentalDtosToRentals(rentalDtos);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении моих аренд: {ex.Message}");
            }
        }

        public async Task<List<Rental>> GetActiveRentalsAsync()
        {
            try
            {
                var rentalDtos = await _apiService.GetAsync<List<RentalDTO>>(
                    $"{AppSettings.ApiUrl}/rentals/active");

                return MapRentalDtosToRentals(rentalDtos);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении активных аренд: {ex.Message}");
            }
        }

        public async Task<Rental> GetRentalByIdAsync(int id)
        {
            try
            {
                var rentalDto = await _apiService.GetAsync<RentalDTO>($"{AppSettings.ApiUrl}/rentals/{id}");
                return MapRentalDtoToRental(rentalDto);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении аренды: {ex.Message}");
            }
        }

        public async Task<Rental> CreateRentalAsync(CreateRentalDTO request)
        {
            try
            {
                var rentalDto = await _apiService.PostAsync<RentalDTO>($"{AppSettings.ApiUrl}/rentals", request);
                return MapRentalDtoToRental(rentalDto);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при создании аренды: {ex.Message}");
            }
        }

        public async Task<decimal> CompleteRentalAsync(int rentalId)
        {
            try
            {
                //Используем правильный endpoint из API
                var response = await _apiService.PostAsync<Dictionary<string, decimal>>(
                    $"{AppSettings.ApiUrl}/rentals/{rentalId}/complete",
                    new { });

                //В ответе должен быть totalPrice
                if (response.ContainsKey("totalPrice"))
                    return response["totalPrice"];
                else if (response.ContainsKey("TotalPrice"))
                    return response["TotalPrice"];
                else
                    throw new Exception("Некорректный ответ от сервера");
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при завершении аренды: {ex.Message}");
            }
        }

        public async Task<bool> DeleteRentalAsync(int id)
        {
            try
            {
                return await _apiService.DeleteAsync($"{AppSettings.ApiUrl}/rentals/{id}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при удалении аренды: {ex.Message}");
            }
        }

        //Вспомогательные методы для маппинга
        private List<Rental> MapRentalDtosToRentals(List<RentalDTO> rentalDtos)
        {
            if (rentalDtos == null) return new List<Rental>();

            return rentalDtos.Select(dto => new Rental
            {
                Id = dto.Id,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                TotalCost = dto.TotalCost,
                BikeId = dto.BikeId,
                BikeModel = dto.BikeModel ?? "Неизвестная модель",
                UserId = dto.UserId,
                UserLogin = dto.UserLogin ?? "Неизвестный пользователь",
                RentalStatusId = dto.RentalStatusId,
                RentalStatusName = dto.RentalStatusName ?? "Неизвестный статус"
            }).ToList();
        }

        private Rental MapRentalDtoToRental(RentalDTO dto)
        {
            return new Rental
            {
                Id = dto.Id,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                TotalCost = dto.TotalCost,
                BikeId = dto.BikeId,
                BikeModel = dto.BikeModel ?? "Неизвестная модель",
                UserId = dto.UserId,
                UserLogin = dto.UserLogin ?? "Неизвестный пользователь",
                RentalStatusId = dto.RentalStatusId,
                RentalStatusName = dto.RentalStatusName ?? "Неизвестный статус"
            };
        }
    }
}