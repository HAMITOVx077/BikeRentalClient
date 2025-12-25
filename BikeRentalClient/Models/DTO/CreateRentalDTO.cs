using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BikeRentalClient.Models.DTO
{
    public class CreateRentalDTO
    {
        [Required]
        public int BikeId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int RentalStatusId { get; set; } = 1;
    }
}
