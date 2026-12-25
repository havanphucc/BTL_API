using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class MemberShipPlans
    {
        public string PlanID { get; set; } = string.Empty;
        public string PlanName { get; set; } = string.Empty ;
        public int Duration { get; set; }
        public string DurationType { get; set; } = string.Empty;
        public decimal Plan_price { get; set; }
    }

    public class CreateMemberShipPlansDto
    {
        public string PlanName { get; set; } = string.Empty;
        public int Duration { get; set; }
        public string DurationType { get; set; } = string.Empty;
        public decimal Plan_price { get; set; }
    }

    public class UpdateMemberShipPlansDto
    {
        public string PlanName { get; set; } = string.Empty;
        public int Duration { get; set; }
        public string DurationType { get; set; } = string.Empty;
        public decimal Plan_price { get; set; }
    }
}
