using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bilguunbold_UWP.Models;

namespace Bilguunbold_UWP.Data
{
    public interface IRegionRepostory
    {
        Task<List<Region>> GetRegions();
        Task<Region> GetRegion(int ID);

        //Full CRUD
        Task AddRegion(Region regionToAdd);
        Task UpdateRegion(Region regionToUpdate);
        Task DeleteRegion(Region regionToRemove);
    }
}
