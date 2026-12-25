using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Facilites
    {
        public string FacilityID { get; set; } = string.Empty;
        public string Name_F { get; set; } = string.Empty;
        public string Address_F { get; set; } = string.Empty;
    }

    public class CreateFacilitesDto
    {
        public string Name_F { get; set; } = string.Empty;
        public string Address_F { get; set; } = string.Empty;
    }

    public class UpdateFacilitesDto
    {
        public string Name_F { get; set; } = string.Empty;
        public string Address_F { get; set; } = string.Empty;
    }
}
