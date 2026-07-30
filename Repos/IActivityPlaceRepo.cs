using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BeinHazmanimFinderAPI.Models;

namespace BeinHazmanimFinderAPI.Repos
{
    public interface IActivityPlaceRepo
    {
        Task<IEnumerable<ActivityPlace>> GetAll();
        Task<ActivityPlace?> GetById(int id);
        Task<ActivityPlace> Create(ActivityPlace activityPlace);
        Task<ActivityPlace?> Update(int id, ActivityPlace activityPlace);
        Task<bool> Delete(int id);
        
    }
}