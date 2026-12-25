using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Trainer
    {
        public string TrainerID { get; set; } = string.Empty;
        public string UserID { get; set; } = string.Empty;
        public string Name_T { get; set; } = string.Empty;
        public string Gender_T { get; set; } = string.Empty;
        public string Phone_T { get; set; } = string.Empty;
        public string Email_T { get; set; } = string.Empty;
        public string Expertise_T { get; set; } = string.Empty;
    }

    public class CreateTrainerDto
    {
        public string UserID { get; set; } = string.Empty;
        public string Name_T { get; set; } = string.Empty;
        public string Gender_T { get; set; } = string.Empty;
        public string Phone_T { get; set; } = string.Empty;
        public string Email_T { get; set; } = string.Empty;
        public string Expertise_T { get; set; } = string.Empty;
    }

    public class UpdateTrainerDto
    {
        public string Name_T { get; set; } = string.Empty;
        public string Gender_T { get; set; } = string.Empty;
        public string Phone_T { get; set; } = string.Empty;
        public string Email_T { get; set; } = string.Empty;
        public string Expertise_T { get; set; } = string.Empty;
    }
}
