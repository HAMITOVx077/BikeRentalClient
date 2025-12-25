using BikeRentalClient.Models;

namespace BikeRentalClient.Services
{
    public interface IApiService
    {
        //Базовые методы запросов
        Task<T> GetAsync<T>(string url);
        Task<T> PostAsync<T>(string url, object data);
        Task<T> PutAsync<T>(string url, object data);
        Task<bool> DeleteAsync(string url);

        //Методы управления велосипедами
        Task<List<Bike>> GetBikesAsync();
        Task<bool> CreateBikeAsync(Bike bike);
        Task<bool> UpdateBikeAsync(Bike bike);
        Task<bool> DeleteBikeAsync(int id);

        //Методы управления арендами
        Task<List<Rental>> GetAllRentalsAsync();
        Task<bool> CompleteRentalAsync(int rentalId);
    }
}