using System.ComponentModel.DataAnnotations;

namespace BeinHazmanimFinderAPI.Models
{
    public class Accommodation
    {
        public int Id {get;set;}

        [Required]
        [StringLength(70)]
        public string Name {get;set;} = string.Empty;

        
    }
}