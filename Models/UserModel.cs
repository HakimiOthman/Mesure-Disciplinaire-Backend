using MesureDisciplinaire.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace MesureDisciplinaire.Models
{
    public interface UserModel
    {
        public string Id { get; set; }
        public string? CIN { get; set; }
        public string? First_Name { get; set; }
        public string? Last_Name { get; set; }

        public string? Address { get; set; }
        public string? Email { get; set; }

        public DateTime? Hiring_Date { get; set; }
        public string? Gender { get; set; }
        public string? Tel { get; set; }
        public string? Status { get; set; }
        public string? Contract_Type { get; set; } 
        public string? Position { get; set; }
        public string? Local_Job_Title { get; set; }
        public string? Site_Code { get; set; }
        public string? Site { get; set; }
        public string? Department { get; set; }
        public string? Business_Unit { get; set; }
        public string? Segment { get; set; }
        public string? Account_Status { get; set; }
        public string? SupervisorId { get; set; }
        public string? Role { get; set; }
        public string? photo { get; set; }
        public DateTime? CreationDate { get; set; }
        public bool? Deleted { get; set; }   
    }
}
