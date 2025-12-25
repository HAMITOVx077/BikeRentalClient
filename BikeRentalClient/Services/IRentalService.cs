using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BikeRentalClient.Models;
using BikeRentalClient.Models.DTO;

namespace BikeRentalClient.Services
{
    public interface IRentalService
    {
        Task<List<Rental>> GetAllRentalsAsync();
        Task<List<Rental>> GetMyRentalsAsync();
        Task<List<Rental>> GetActiveRentalsAsync();
        Task<Rental> GetRentalByIdAsync(int id);
        Task<Rental> CreateRentalAsync(CreateRentalDTO request);
        Task<decimal> CompleteRentalAsync(int rentalId);
        Task<bool> DeleteRentalAsync(int id);
    }
}