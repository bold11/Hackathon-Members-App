using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bilguunbold_UWP.Models
{
    public class Region
    {
        public int ID { get; set; }
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";

        //navigation prop
        public ICollection<Member> Members { get; set; } = new HashSet<Member>();
    }

}
