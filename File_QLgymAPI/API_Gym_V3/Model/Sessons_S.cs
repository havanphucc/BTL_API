using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Sessions
    {
        public string SessionID { get; set; } = string.Empty;
        public string ScheduleID { get; set; } = string.Empty;
        public string Notes_S { get; set; } = string.Empty;
    }

    public class CreateSessionsDto
    {
        public string ScheduleID { get; set; } = string.Empty;
        public string Notes_S { get; set; } = string.Empty;
    }

    public class UpdateSessionsDto
    {
        public string Notes_S { get; set; } = string.Empty;
    }

}
