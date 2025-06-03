using System.ComponentModel.DataAnnotations;
namespace MesureDisciplinaire.Models
{
    public class EmployeeModel
    {
        
            [Key]
            public string? Id { get; set; }

            public string? Cin { get; set; } = null;
            public string? Gender { get; set; } = null;
            public string? Last_Name { get; set; } = null;
            public string? First_Name { get; set; } = null;
            public DateTime? Birth_Date { get; set; }
            public string? Address { get; set; } = null;
            public string? Tel { get; set; } = null;
            public string? Position { get; set; } = null;
            public string? Site { get; set; } = null;
            public string? Department { get; set; } = null;
            public string? Business_Unit { get; set; } = null;
            public string? Segment { get; set; } = null;
            public string? Local_Job_Title { get; set; } = null;
            public DateTime? Hiring_Date { get; set; }
            public string? Email { get; set; } = null;
            public string? Status { get; set; } = null;

            public string? SupervisorId { get; set; } = null;  // You can replace string with another entity if needed

            //public string? Contract_Type { get; set; } = null;
            public bool WithAccount { get; set; } = false;
            public bool? Deleted { get; set; } = false; // Indicates if the employee is deleted
            public DateTime? CreationDate { get; set; } = DateTime.Now;
            public DateTime? Updated_At{ get; set; } = DateTime.Now;


    }

}
