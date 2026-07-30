using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BeinHazmanimFinderAPI.Enums;
using BeinHazmanimFinderAPI.Models;

namespace BeinHazmanimFinderAPI.Repos
{
    public class ActivityPlaceRepo : IActivityPlaceRepo
    {
        private readonly List<ActivityPlace> _activityPlaces;
        private int _nextId;

        public ActivityPlaceRepo()
        {
            _activityPlaces = new()
            {
                new ActivityPlace
                {
                    Id =  1,
                    Name =  "Cafe Rimon",
                    Category = Categories.Restaurant,
                    City =  "Jerusalem",
                    Area = "City Center",
                    TargetAudience = TargetsAudiences.Families,
                    PricePerPerson = 90,
                    MinimumAge =  0,
                    AvailableDate = new DateTime(2026,08,01),
                    IsAccessible = true,
                    RequiresKashrut = true,
                    KashrutAuthority = KashrutAuthorities.EidaCharedit
                }
            };
            _nextId = _activityPlaces.Any() ? _activityPlaces.Max(a => a.Id) + 1: 1;
        }

        public async Task<ActivityPlace> Create(ActivityPlace activityPlace)
        {
            await Task.Delay(10);
            activityPlace.Id = _nextId++;
            _activityPlaces.Add(activityPlace);
            return activityPlace;
        }

        public async Task<bool> Delete(int id)
        {
            var exist = await GetById(id);
            if(exist == null) return false;

            _activityPlaces.Remove(exist);
            return true;
        }

        public async Task<IEnumerable<ActivityPlace>> GetAll()
        {
            await Task.Delay(10);
            return _activityPlaces;
        }



        public async Task<ActivityPlace?> GetById(int id)
        {
            await Task.Delay(10);
            return _activityPlaces.FirstOrDefault(a => a.Id == id);
        }



        public async Task<ActivityPlace?> Update(int id, ActivityPlace activityPlace)
        {
            var exist = await GetById(id);
            if(exist == null) return null;

            exist.Name = activityPlace.Name;
            exist.Category = activityPlace.Category;
            exist.City = activityPlace.City;
            exist.Area = activityPlace.Area;
            exist.TargetAudience = activityPlace.TargetAudience;
            exist.PricePerPerson = activityPlace.PricePerPerson;
            exist.MinimumAge = activityPlace.MinimumAge;
            exist.AvailableDate = activityPlace.AvailableDate;
            exist.IsAccessible = activityPlace.IsAccessible;
            exist.RequiresKashrut = activityPlace.RequiresKashrut;
            exist.KashrutAuthority = activityPlace.KashrutAuthority;

            return exist;
        }
    }
}