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
    public class ChallengeRepository : IChallengeRepository
    {

        private readonly HttpClient client = new HttpClient();

        public ChallengeRepository()
        {
            client.BaseAddress = Jeeves.DBUri;
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task<List<Challenge>> GetChallenges()
        {
            HttpResponseMessage response = await client.GetAsync("api/challenge");
            if (response.IsSuccessStatusCode)
            {
                List<Challenge> challenges = await response.Content.ReadAsAsync<List<Challenge>>();
                return challenges;
            }
            else
            {
                var ex = Jeeves.CreateApiException(response);
                throw ex;
            }
        }

        public async Task<Challenge> GetChallenge(int ChallengeID)
        {
            HttpResponseMessage response = await client.GetAsync($"api/challenge/{ChallengeID}");
            if (response.IsSuccessStatusCode)
            {
                Challenge challenge = await response.Content.ReadAsAsync<Challenge>();
                return challenge;
            }
            else
            {
                var ex = Jeeves.CreateApiException(response);
                throw ex;
            }
        }

        public async Task AddChallenge(Challenge challengeToAdd)
        {
            var response = await client.PostAsJsonAsync("/api/challenge", challengeToAdd);
            if (!response.IsSuccessStatusCode)
            {
                var ex = Jeeves.CreateApiException(response);
                throw ex;
            }
        }

        public async Task UpdateChallenge(Challenge challengeToUpdate)
        {
            var response = await client.PutAsJsonAsync($"/api/challenge/{challengeToUpdate.ID}", challengeToUpdate);
            if (!response.IsSuccessStatusCode)
            {
                var ex = Jeeves.CreateApiException(response);
                throw ex;
            }
        }

        public async Task DeleteChallenge(Challenge challengeToRemove)
        {
            var response = await client.DeleteAsync($"/api/challenge/{challengeToRemove.ID}");
            if (!response.IsSuccessStatusCode)
            {
                var ex = Jeeves.CreateApiException(response);
                throw ex;
            }
        }
    }
}
