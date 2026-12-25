using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Schedules
    {
        public string ScheduleID { get; set; } = string.Empty;
        public string MemberID { get; set; } = string.Empty;
        public string TrainerID { get; set; } = string.Empty;
        public string FacilityID { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Status_SCH { get; set; } = string.Empty;
    }

    public class CreateSchedulesDto
    {
        public string MemberID { get; set; } = string.Empty;
        public string TrainerID { get; set; } = string.Empty;
        public string FacilityID { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }

    public class UpdateSchedulesDto
    {
        public string FacilityID { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Status_SCH { get; set; } = string.Empty;
    }
}
