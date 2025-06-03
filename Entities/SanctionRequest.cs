using MesureDisciplinaire.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MesureDisciplinaire.Entities
{
    public class SanctionRequest
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Description { get; set; }
        public DateTime Request_Date { get; set; }
        public string Details { get; set; }

        [ForeignKey("Fault")]
        public int FaultId { get; set; }
        public virtual Fault? Fault { get; set; }

        [ForeignKey("Emloyee")]
        public string EmployeeId { get; set; }
        public virtual Employee? Employee { get; set; }

        [ForeignKey("Requester")]
        public string RequesterId { get; set; }
        public virtual User? Requester { get; set; }

        [ForeignKey("LastValidator")]
        public string? LastValidatorId { get; set; } = null ; // who's gonna vaidate it currently, by default it might be the requester just to keep  tracking and knowing who's gonna validate it now 
        public virtual User? LastValidator {  get; set; }
        public string? Attachments { get; set; }

        public string? ValidationLevel {  get; set; }

        public bool? validate { get; set; } = null; 
        public bool? IsCancelled { get; set; } = false;
        public virtual Decision? Decision { get; set; }
        public virtual Meeting? Meeting { get; set; }

        public ICollection<RequestStatuses> Statuses { get; set; }

    }
}
