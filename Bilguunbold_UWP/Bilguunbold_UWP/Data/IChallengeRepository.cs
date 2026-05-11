using Bilguunbold_UWP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bilguunbold_UWP.Data
{
    public interface IChallengeRepository
    {
        Task<List<Challenge>> GetChallenges();
        Task<Challenge> GetChallenge(int ID);

        //Full CRUD
        Task AddChallenge(Challenge challengeToAdd);
        Task UpdateChallenge(Challenge challengeToUpdate);
        Task DeleteChallenge(Challenge challengeToRemove);
    }
}
