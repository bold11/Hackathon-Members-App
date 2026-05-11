using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bilguunbold_UWP.Models
{
    public class Member 
    {
        public int ID { get; set; }
        public string Summary => FormalName + " - " + MCode;

        public string FullName =>
            FirstName +
            (string.IsNullOrEmpty(MiddleName) ? " " :
                (" " + MiddleName[0] + ". ").ToUpper()) +
            LastName;

        public string FormalName =>
            LastName + ", " + FirstName +
            (string.IsNullOrEmpty(MiddleName) ? "" :
                (" " + MiddleName[0] + ".").ToUpper());
        public string MCode => "M:" + MemberCode.PadLeft(7, '0');
        public string Age
        {
            get
            {
                DateTime today = DateTime.Today;
                int a = today.Year - DOB.Year
                    - ((today.Month < DOB.Month ||
                        (today.Month == DOB.Month && today.Day < DOB.Day)) ? 1 : 0);
                return a.ToString();
            }
        }

        public string FirstName { get; set; } = "";
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = "";
        public string MemberCode { get; set; } = "0000000";
        public DateTime DOB { get; set; }
        public int SkillRating { get; set; }
        public int YearsExperience { get; set; }
        public string Category { get; set; } = "";
        public string Organization { get; set; } = "";

        //Rowversion
        public byte[]? RowVersion { get; set; }

        //fk
        public int RegionID { get; set; }
        public Region? Region { get; set; }

        public int ChallengeID { get; set; }
        public Challenge? Challenge { get; set; }
    }
}
