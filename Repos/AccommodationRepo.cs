using BeinHazmanimFinderAPI.Models;
using BeinHazmanimFinderAPI.Enums;
using System.Text.Json;


namespace BeinHazmanimFinderAPI.Repos
{
    public class AccommodationRepo : IAccommodationRepo
    {
        private readonly List<Accommodation> _accommodationRepo;
        private int _nextId;

        public AccommodationRepo()
        {
            _accommodationRepo = new()
            {
                new Accommodation
                {
                    Id =  1,
                    Name = "King David Suites",
                    AccommodationType = AccommodationsTypes.Hotel,
                    City = "Jerusalem",
                    Area = "City Center",
                    kashrutAuthority =  KashrutAuthorities.EidaCharedit,
                    PricePerNight =  950,
                    MaximumGuests =  4,
                    AvailableFrom =  new DateTime(2026,08,01),
                    IsAccessible =  true,
                    IsAbroad =  false
                }
            };
            _nextId = _accommodationRepo.Any() ? _accommodationRepo.Max(a => a.Id) + 1: 1;
        }

        public async Task<Accommodation> Create(Accommodation accommodation)
        {
            await Task.Delay(10);
            accommodation.Id = _nextId++;
            _accommodationRepo.Add(accommodation);
            return accommodation;
        }

        public async Task<bool> Delete(int id)
        {
            var exist = await GetById(id);
            if(exist == null) return false;

            _accommodationRepo.Remove(exist);
            return true;
        }



        public async Task<IEnumerable<Accommodation>> GetAllAsync()
        {
            await Task.Delay(10);
            return _accommodationRepo;
        }

        public async Task<Accommodation?> GetById(int id)
        {
            await Task.Delay(10);
            return _accommodationRepo.FirstOrDefault(a => a.Id == id);
        }



        public async Task<Accommodation?> Update(int id, Accommodation accommodation)
        {
            var exist = await GetById(id);
            if(exist == null) return null;

            exist.Name = accommodation.Name;
            exist.AccommodationType = accommodation.AccommodationType;
            exist.City = accommodation.City;
            exist.Area = accommodation.Area;
            exist.kashrutAuthority = accommodation.kashrutAuthority;
            exist.PricePerNight = accommodation.PricePerNight;
            exist.MaximumGuests = accommodation.MaximumGuests;
            exist.AvailableFrom = accommodation.AvailableFrom;
            exist.IsAccessible = accommodation.IsAccessible;
            exist.IsAbroad = accommodation.IsAbroad;

            return exist;
        }
    }
}