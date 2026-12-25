using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Checkins
    {
        public string CheckID { get; set; } = string.Empty;
        public string MemberID { get; set; } = string.Empty;
        public string SessionID { get; set; } = string.Empty;
        public DateTime CheckInTime { get; set; }
        public DateTime CheckOutTime { get; set; }
    }

    public class CreateCheckinsDto
    {
        public string MemberID { get; set; } = string.Empty;
        public string SessionID { get; set; } = string.Empty;
    }

}
