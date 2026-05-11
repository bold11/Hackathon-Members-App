using Bilguunbold_UWP.Models;
using Bilguunbold_UWP.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Bilguunbold_UWP.Data
{
    public class RegionRepostory : IRegionRepostory
    {
        private readonly HttpClient client = new HttpClient();

        public RegionRepostory()
        {
           client.BaseAddress = Jeeves.DBUri;
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task<List<Region>> GetRegions()
        {
            HttpResponseMessage response = await client.GetAsync("api/region");
                if (response.IsSuccessStatusCode)
                {
                    List<Region> regions = await response.Content.ReadAsAsync<List<Region>>();
                    return regions;
                }
                else
                {
                    var ex = Jeeves.CreateApiException(response);
                    throw ex;
                }

        }

        public async Task<Region> GetRegion(int RegionID)
        {
            HttpResponseMessage response = await client.GetAsync($"api/region/{RegionID}");

            if (response.IsSuccessStatusCode)
            {
                Region region = await response.Content.ReadAsAsync<Region>();
                return region;
            }
            else
            {
                var ex = Jeeves.CreateApiException(response);
                throw ex;
            }
        }

        public async Task AddRegion(Region regionToAdd)
        {
            var response = await client.PostAsJsonAsync("/api/region", regionToAdd);
            if (!response.IsSuccessStatusCode)
            {
                var ex = Jeeves.CreateApiException(response);
                throw ex;
            }
        }

        public async Task UpdateRegion(Region regionToUpdate)
        {
            var response = await client.PutAsJsonAsync($"/api/region/{regionToUpdate.ID}", regionToUpdate);
            if (!response.IsSuccessStatusCode)
            {
                var ex = Jeeves.CreateApiException(response);
                throw ex;
            }
        }

        public async Task DeleteRegion(Region regionToRemove)
        {
            var response = await client.DeleteAsync($"/api/region/{regionToRemove.ID}");
            if (!response.IsSuccessStatusCode)
            {
                var ex = Jeeves.CreateApiException(response);
                throw ex;
            }
        }
    }
}
