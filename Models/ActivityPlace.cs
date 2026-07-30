using System.ComponentModel.DataAnnotations;
using BeinHazmanimFinderAPI.Enums;


namespace BeinHazmanimFinderAPI.Models
{
    public class ActivityPlace
    {
        public int Id { get; set; }

        [Required]
        [StringLength(70)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(35)]
        public Categories Category {get;set;} = Categories.Default;

        [Required]
        [StringLength(40)]
        public string City { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Area { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public TargetsAudiences TargetAudience {get;set;} = TargetsAudiences.Default;

        [Required]
        [Range(0,1000)]
        public decimal PricePerPerson {get;set;}

        [Required]
        [Range(0,18)]
        public int MinimumAge {get;set;}

        [Required]
        public DateTime AvailableDate {get;set;}

        [Required]
        public bool IsAccessible {get;set;} = false;

        [Required]
        public bool RequiresKashrut {get;set;} = false;

        [StringLength(50)]
        public KashrutAuthorities? KashrutAuthority {get;set;}
    }
}