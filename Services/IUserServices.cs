using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BeinHazmanimFinderAPI.Models;

namespace BeinHazmanimFinderAPI.Services
{
    public interface IUserServices
    {
        Task<IEnumerable<string>> DistinctAccommodationTypes();
        Task<IEnumerable<ActivityPlace>> SearchActivityPlaces(string? category, 
                                                                    string? city, 
                                                                    decimal? naxPrice, 
                                                                    string? audience);
        Task<IEnumerable<Accommodation>> SearchAccommodation(string? city, decimal? maxPrice, bool? accessible);                                                            
    }
}