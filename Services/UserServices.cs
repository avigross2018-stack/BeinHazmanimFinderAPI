using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BeinHazmanimFinderAPI.Enums;
using BeinHazmanimFinderAPI.Models;
using BeinHazmanimFinderAPI.Repos;

namespace BeinHazmanimFinderAPI.Services
{
    public class UserServices : IUserServices
    {
        private IActivityPlaceRepo _activityPlaces;
        private IAccommodationRepo _accommodationRepo;

        public UserServices(IActivityPlaceRepo placeRepo, IAccommodationRepo accommodationRepo)
        {
            _activityPlaces = placeRepo;
            _accommodationRepo = accommodationRepo;
        }

        public async Task<IEnumerable<Accommodation>> SearchAccommodation(string? city, decimal? maxPrice, bool? accessible)
        {

            var result = await _accommodationRepo.GetAllAsync();
            if(maxPrice != null)
            {
                result = result.Where(a => a.PricePerNight <= maxPrice).OrderByDescending(a => a.PricePerNight);
            }
            if(city != null)
            {
                result = result.Where(a => a.City == city);
            }
            if(accessible != null)
            {
                result = result.Where(a => a.IsAccessible == accessible);
            }
            return result;
                        
        }

        public async Task<IEnumerable<ActivityPlace>> SearchActivityPlaces(string? category, 
                                                            string? city, 
                                                            decimal? naxPrice, 
                                                            string audience)
        {

            var result = await _activityPlaces.GetAll();
            if(category != null)
            {
                if(Enum.TryParse<Categories>(category, true, out Categories categories)){
                result = result.Where(a => a.Category == categories);}
            }
            if(city != null)
            {
                result = result.Where(a => a.City == city);
            }
            if(naxPrice != null)
            {
                result = result.Where(a => a.PricePerPerson <= naxPrice).OrderByDescending(a => a.PricePerPerson);
            }
            
            Enum.TryParse(audience, true, out TargetsAudiences targetsAudiences);
            result = result.Where(a => a.TargetAudience == targetsAudiences);
            

            return result;
        }

        public async Task<IEnumerable<string>> DistinctAccommodationTypes()
        {

            var places = await _accommodationRepo.GetAllAsync();

            places.DistinctBy(a => a.AccommodationType).ToList();


            var placesTypes = places
                        .Select(t => t.AccommodationType.ToString())
                        .ToList();

            return placesTypes;
        }
    }
}