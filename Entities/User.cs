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
        [Key, MaxLength(15)]
        public string Id { get; set; }


        public string? CIN { get; set; }
        public string First_Name {  get; set; }
        public string Last_Name {  get; set; }
        
        public string? Address { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }

        public DateTime? Hiring_Date { get; set; } = DateTime.UtcNow;
        public string? Gender { get; set; }
        public string? Tel { get; set; }
        public string? Status { get; set; }
        public string? Contract_Type { get; set; } = null;
        public string? Position { get; set; }
        public string? Local_Job_Title { get; set; }
        public string? Site_Code { get; set; }
        public string? Site { get; set; }
        public string? Department { get; set; }
        public string? Business_Unit { get; set; }
        public string? Segment  { get; set; }
        public string Account_Status { get; set; } = "Active"; 

        [ForeignKey("Supervisor")]
        public string? SupervisorId { get; set; } = null;
        public virtual Employee Supervisor { get; set; } 
        public string Role { get; set; } = "guest";
        public bool Deleted { get; set; } = false;
        public string? photo { get; set; } = null;

        public DateTime? CreationDate { get; set; } = DateTime.Now;

        public ICollection<Notification>? Notifications { get; set; } = new List<Notification>();


        public UserAr? userAr { get; set; } = null;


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
