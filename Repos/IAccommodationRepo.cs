using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BeinHazmanimFinderAPI.Models;

namespace BeinHazmanimFinderAPI.Repos
{
    public interface IAccommodationRepo
    {
        Task<IEnumerable<Accommodation>> GetAllAsync();
        Task<Accommodation?> GetById(int id);
        Task<Accommodation> Create(Accommodation accommodation);
        Task<Accommodation?> Update(int id, Accommodation accommodation);
        Task<bool> Delete(int id);        
    }
}