using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class AuditLog
    {
        public string AuditlogID { get; set; } = string.Empty;
        public string UserID { get; set; } = string.Empty;
        public string MemberShipID { get; set; } = string.Empty;
        public string OldPlanID { get; set; } = string.Empty;
        public string NewPlanID { get; set; } = string.Empty;
        public string Action_AL { get; set; } = string.Empty;
        public DateTime ChangeAt { get; set; }
    }


    public class CreateAuditLogDto
    {
        public string UserID { get; set; } = string.Empty;
        public string MemberShipID { get; set; } = string.Empty;
        public string OldPlanID { get; set; } = string.Empty;
        public string NewPlanID { get; set; } = string.Empty;
        public string Action_AL { get; set; } = string.Empty;
    }

}
