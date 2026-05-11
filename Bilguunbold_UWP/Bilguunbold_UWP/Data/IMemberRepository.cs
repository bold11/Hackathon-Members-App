using Bilguunbold_UWP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bilguunbold_UWP.Data
{
    public interface IMemberRepository
    {
        Task<List<Member>> GetMembers();
        Task<Member> GetMember(int ID);
        Task<List<Member>> GetMembersByChallenge(int ChallengeID);
        Task<List<Member>> GetMembersByRegion(int RegionID);

        //Full CRUD for members
        Task AddMember(Member memberToAdd);
        Task UpdateMember(Member memberToUpdate);
        Task DeleteMember(Member memberToDelete);
    }
}
