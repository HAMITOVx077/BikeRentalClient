using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BikeRentalClient.Models.DTO
{
    public class UpdateBikeDTO
    {
        [Required]
        [StringLength(100)]
        public string Model { get; set; } = string.Empty;

        public bool IsAvailable { get; set; }

        [Range(0.01, 1000)]
        public decimal PricePerHour { get; set; }
    }
}
