using System.ComponentModel.DataAnnotations;
using BeinHazmanimFinderAPI.Enums;

namespace BeinHazmanimFinderAPI.Models
{
    public class Accommodation
    {
        public int Id { get; set; }

        [Required]
        [StringLength(70)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public AccommodationsTypes AccommodationType { get; set; } = AccommodationsTypes.Default;

        [Required]
        [StringLength(40)]
        public string City { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Area { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public KashrutAuthorities kashrutAuthority { get; set; } = KashrutAuthorities.Default;

        [Required]
        [Range(0, 10_000)]
        public decimal PricePerNight { get; set; }

        [Required]
        [Range(1, 500)]
        public int MaximumGuests { get; set; }

        [Required]
        public DateTime AvailableFrom { get; set; }

        [Required]
        public bool IsAccessible { get; set; } = false;

        [Required]
        public bool IsAbroad { get; set; } = false;
    }
}