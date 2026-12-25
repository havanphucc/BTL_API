using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class MemberShip
    {
        public string MemberShipID { get; set; } = string.Empty;
        public string MemberID { get; set; } = string.Empty;
        public string PlanID { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status_MS { get; set; } = string.Empty;
    }

    public class CreateMemberShipDto
    {
        public string MemberID { get; set; } = string.Empty;
        public string PlanID { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }

    public class UpdateMemberShipDto
    {
        public string PlanID { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status_MS { get; set; } = string.Empty;

        public string UserID { get; set; } = string.Empty;
    }
}
