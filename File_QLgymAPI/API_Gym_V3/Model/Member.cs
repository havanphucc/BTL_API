using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{

        public class Member
        {
            public string MemberID { get; set; } = string.Empty;
            public string UserID { get; set; } = string.Empty;
            public string Name_M { get; set; } = string.Empty;
            public string Phone_M { get; set; } = string.Empty;
            public string Email_M { get; set;} = string.Empty;
            public string Status_M {  get; set; } = string.Empty;
        }

        public class CreateMemberDto
        {
            public string UserID { get; set; } = string.Empty;
            public string Name_M { get; set; } = string.Empty;
            public string Phone_M { get; set; } = string.Empty;
            public string Email_M { get; set;} = string.Empty;
        }

        public class UpdateMemberDto
        {
            public string Name_M { get; set; } = string.Empty;
            public string Phone_M { get; set; } = string.Empty;
            public string Email_M { get; set;} = string.Empty;
            public string Status_M {  get; set; } = string.Empty;
        }
}
