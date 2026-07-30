using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace BeinHazmanimFinderAPI.Models
{
    public class FilteredActivityPlace
    {
        [Required]
        public int AccommodationId { get; set; }

        [Required]
        public string AccommodationName { get; set; }

        [Required]
        public string City { get; set; }

        [Required]
        public string Area { get; set; }

        [Required]
        public int NearbyActivityCount { get; set; }
    }
}