using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace MesureDisciplinaire.Entities
{
    public class User
    {
        // just for now
        [Key, MaxLength(36)]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public string Id { get; set; }
        public string CIN { get; set; }
        public string? First_Name { get; set; }
        public  string? Last_Name { get; set; }
        public string? Email { get; set; } = null;
        public string? Password { get; set; } = null;

        public string Account_Status { get; set; } = "Active"; 

        public string Role { get; set; } = "guest";
        public bool Deleted { get; set; } = false;
        public string? photo { get; set; } = null;

        public DateTime? CreationDate { get; set; } = DateTime.Now;
        [ForeignKey("EmployeeId")]
        public string? EmployeeId { get; set; } 
        public Employee? Employee { get; set; } = null;
        [ForeignKey("SupervisorId")]
        public string? SupervisorId { get; set; }
        public virtual Employee? Supervisor { get; set; } = null;
        public ICollection<Notification>? Notifications { get; set; } = new List<Notification>();


        public UserAr? userAr { get; set; } = null;

        public override string ToString()
        {
            return $"Id: {Id}, CIN: {CIN ?? "N/A"}, First Name: {First_Name}, Last Name: {Last_Name}, " +
                   $"Email: {Email ?? "N/A"}, Account Status: {Account_Status}, Role: {Role}, " +
                   $"SupervisorId: {SupervisorId ?? "N/A"}, EmployeeId: {EmployeeId ?? "N/A"}";
        }
        //public override string ToString()
        //{
        //    return $"Id: {Id}, CIN: {CIN ?? "N/A"}, First Name: {First_Name}, Last Name: {Last_Name}, " +
        //           $"Adresse: {Address ?? "N/A"}, Email: {Email}, Password: {Password}, Hiring Date: {Hiring_Date}, " +
        //           $"Gender: {Gender ?? "N/A"}, Tel: {Tel ?? "N/A"}, Status: {Status ?? "N/A"}, " +
        //           $"Contract Type: {Contract_Type ?? "N/A"}, Position: {Position ?? "N/A"}, " +
        //           $"Local Job Title: {Local_Job_Title ?? "N/A"}, Site Code: {Site_Code ?? "N/A"}, " +
        //           $"Site: {Site ?? "N/A"}, Department: {Department ?? "N/A"}, Business Unit: {Business_Unit ?? "N/A"}, " +
        //           $"Segment: {Segment ?? "N/A"}, Account Status: {Account_Status}, SupervisorId: {SupervisorId ?? "N/A"}, " +
        //           $"Role: {Role}";
        //}

    }
}
