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
    public class MemberRepository : IMemberRepository
    {
        private readonly HttpClient client = new HttpClient();
        public MemberRepository()
        {
            client.BaseAddress = Jeeves.DBUri;
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }
        public async Task<List<Member>> GetMembers()
        {
            HttpResponseMessage response = await client.GetAsync("api/member");
            if(response.IsSuccessStatusCode)
            {
                List<Member> Members = await response.Content.ReadAsAsync<List<Member>>();
                return Members;
            }
            else
            {
                var ex = Jeeves.CreateApiException(response);
                throw ex;
            }
        }


        public async Task<List<Member>> GetMembersByRegion(int RegionID)
        {
            HttpResponseMessage response = await client.GetAsync($"api/member/byRegion/{RegionID}");
            if (response.IsSuccessStatusCode)
            {
                List<Member> Members = await response.Content.ReadAsAsync<List<Member>>();

                return Members;
            }
            else
            {
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    throw new Exception("Cannot find any Members for that Region.");
                }
                else
                {
                    throw new Exception("Could not access the list of Members by Region.");
                }
            }
        }
        public async Task<List<Member>> GetMembersByChallenge(int ChallengeID)
        {
            HttpResponseMessage response = await client.GetAsync($"api/member/ByChallenge/{ChallengeID}");
            if (response.IsSuccessStatusCode)
            {
                List<Member> Members = await response.Content.ReadAsAsync<List<Member>>();

                return Members;
            }
            else
            {
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    throw new Exception("Cannot find any Members for that Challenge.");
                }
                else
                {
                    throw new Exception("Could not access the list of Members by Challenge.");
                }
            }
        }

        public async Task<Member> GetMember(int ID)
        {
            HttpResponseMessage response = await client.GetAsync($"api/member/{ID}");
            if (response.IsSuccessStatusCode)
            {
                Member Member = await response.Content.ReadAsAsync<Member>();
                return Member;
            }
            else
            {
                var ex = Jeeves.CreateApiException(response);
                throw ex;
            }
        }

        public async Task AddMember(Member memberToAdd)
        {
            var response = await client.PostAsJsonAsync("/api/member", memberToAdd);
            if (!response.IsSuccessStatusCode)
            {
                var ex = Jeeves.CreateApiException(response);
                throw ex;
            }
        }

        public async Task UpdateMember(Member memberToUpdate)
        {
            var response = await client.PutAsJsonAsync($"/api/member/{memberToUpdate.ID}", memberToUpdate);
            if (!response.IsSuccessStatusCode)
            {
                var ex = Jeeves.CreateApiException(response);
                throw ex;
            }
        }

        public async Task DeleteMember(Member memberToDelete)
        {
            var response = await client.DeleteAsync($"/api/member/{memberToDelete.ID}");
            if (!response.IsSuccessStatusCode)
            {
                var ex = Jeeves.CreateApiException(response);
                throw ex;
            }
        }
    }
}
