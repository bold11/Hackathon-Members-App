using System.ComponentModel.DataAnnotations;

namespace Project1_Bilguunbold.Models
{
    [MetadataType(typeof(RegionMetaData))]
    public class Region
    {
        public int ID { get; set; }
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";

        public byte[]? RowVersion { get; set; }

        //nav property
        public ICollection<Member> Members { get; set; } = new HashSet<Member>();
    }
}
