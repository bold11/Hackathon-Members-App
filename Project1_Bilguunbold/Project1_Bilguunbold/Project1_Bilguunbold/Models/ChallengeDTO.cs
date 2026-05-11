using System.ComponentModel.DataAnnotations;
using System.Security.AccessControl;

namespace Project1_Bilguunbold.Models
{
    public class ChallengeDTO 
    {
        public int ID { get; set; }
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";
        //nav property
        public ICollection<MemberDTO>? Members { get; set; }
    }

}
