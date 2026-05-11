using System.ComponentModel.DataAnnotations;

namespace Project1_Bilguunbold.Models
{
    public class RegionDTO
    {
        public int ID { get; set; }
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";

        public byte[]? RowVersion { get; set; }


        //nav property
        public ICollection<MemberDTO>? Members { get; set; } 
    }
}
