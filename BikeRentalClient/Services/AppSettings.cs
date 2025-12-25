using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BikeRentalClient.Models;
using BikeRentalClient.Models.DTO;

namespace BikeRentalClient.Services
{
    public static class AppSettings
    {
        // Для Windows используем localhost
        public static string ApiBaseUrl => "https://localhost:7225"; // или "http://localhost:5161"

        public static string ApiUrl => $"{ApiBaseUrl}/api";
    }
}
