using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace Bilguunbold_UWP.Models
{
    public class Challenge 
    {
        public int ID { get; set; }
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";

        public ICollection<Member> Members { get; set; } = new HashSet<Member>();
    }

}
