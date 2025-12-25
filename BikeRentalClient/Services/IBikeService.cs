using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BikeRentalClient.Models;
using BikeRentalClient.Models.DTO;

namespace BikeRentalClient.Services
{
    public interface IBikeService
    {
        Task<List<Bike>> GetAllBikesAsync();
        Task<List<Bike>> GetAvailableBikesAsync();
        Task<Bike> GetBikeByIdAsync(int id);
        Task<Bike> CreateBikeAsync(CreateBikeDTO request);
        Task<Bike> UpdateBikeAsync(int id, UpdateBikeDTO request);
        Task<bool> DeleteBikeAsync(int id);
    }
}
