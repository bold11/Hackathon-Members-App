using System.ComponentModel.DataAnnotations;
using System.Security.AccessControl;

namespace Project1_Bilguunbold.Models
{
    [MetadataType(typeof(ChallengeMetaData))]
    public class Challenge : Auditable
    {
        public int ID { get; set; }
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";
        //nav property
        public ICollection<Member> Members { get; set; } = new HashSet<Member>();
    }

}
