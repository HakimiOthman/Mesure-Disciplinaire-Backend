using AutoMapper.Internal.Mappers;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace MesureDisciplinaire.Entities
{


    public class Employee
    {
        public string? Id { get; set; }
        public string?  Cin { get; set; }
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
        [ForeignKey("Supervisor")]
        public string? SupervisorId { get; set; } = null;
        public virtual Employee? Supervisor { get; set; } = null; 
        public bool WithAccount { get; set; } = false;
        public bool? Deleted { get; set; } = false; // Indicates if the employee is deleted
        public override string ToString()
        {
            return $"Id: {Id}, Cin: {Cin}, Gender: {Gender}, Last_Name: {Last_Name}, First_Name: {First_Name}, " +
                   $"Birth_Date: {Birth_Date?.ToString("yyyy-MM-dd") ?? "N/A"}, Address: {Address}, Tel: {Tel}, Position: {Position}, " +
                   $"Site: {Site}, Department: {Department}, Business_Unit: {Business_Unit}, Segment: {Segment}, " +
                   $"Local_Job_Title: {Local_Job_Title}, Hiring_Date: {Hiring_Date?.ToString("yyyy-MM-dd") ?? "N/A"}, " +
                   $"Email: {Email}, Status: {Status}, SupervisorId: {SupervisorId}, WithAccount: {WithAccount}, Deleted: {Deleted}";
        }

    }


}
