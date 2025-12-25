using BikeRentalClient.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace BikeRentalClient.Services
{
    public class ApiService : IApiService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _options;

        public ApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        private async Task AddAuthHeader()
        {
            var token = await SecureStorage.GetAsync("auth_token");
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<T> GetAsync<T>(string url)
        {
            await AddAuthHeader();
            var response = await _httpClient.GetAsync(url);
            return await HandleResponse<T>(response);
        }

        public async Task<T> PostAsync<T>(string url, object data)
        {
            await AddAuthHeader();
            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, content);
            return await HandleResponse<T>(response);
        }

        public async Task<T> PutAsync<T>(string url, object data)
        {
            await AddAuthHeader();
            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync(url, content);
            return await HandleResponse<T>(response);
        }

        public async Task<bool> DeleteAsync(string url)
        {
            await AddAuthHeader();
            var response = await _httpClient.DeleteAsync(url);
            return response.IsSuccessStatusCode;
        }

        private async Task<T> HandleResponse<T>(HttpResponseMessage response)
        {
            var content = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(content);
            }
            return JsonSerializer.Deserialize<T>(content, _options);
        }

        //получение списка велосипедов (то, что искала ViewModel)
        public async Task<List<Bike>> GetBikesAsync()
        {
            return await GetAsync<List<Bike>>("api/bikes");
        }

        //создание велосипеда
        public async Task<bool> CreateBikeAsync(Bike bike)
        {
            await AddAuthHeader();
            // создаем анонимный объект без Id, чтобы он соответствовал CreateBikeDTO
            var dto = new
            {
                Model = bike.Model,
                PricePerHour = bike.PricePerHour,
                IsAvailable = bike.IsAvailable
            };
            var response = await _httpClient.PostAsJsonAsync("api/bikes", dto);
            return response.IsSuccessStatusCode;
        }

        //обновление велосипеда
        public async Task<bool> UpdateBikeAsync(Bike bike)
        {
            await AddAuthHeader();
            var response = await _httpClient.PutAsJsonAsync($"api/bikes/{bike.Id}", bike);
            return response.IsSuccessStatusCode;
        }

        //удаление велосипеда
        public async Task<bool> DeleteBikeAsync(int id)
        {
            return await DeleteAsync($"api/bikes/{id}");
        }

        //получение всех аренд
        public async Task<List<Rental>> GetAllRentalsAsync()
        {
            //в контроллере RentalsController метод GetRentals имеет маршрут [HttpGet] без добавок
            return await GetAsync<List<Rental>>("api/rentals");
        }

        //завершение аренды
        public async Task<bool> CompleteRentalAsync(int rentalId)
        {
            await AddAuthHeader();
            //API возвращает объект с ценой, поэтому используем PostAsync, чтобы сработал HandleResponse
            try
            {
                var response = await _httpClient.PostAsync($"api/rentals/{rentalId}/complete", null);
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }
    }
}