using MesureDisciplinaire.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace MesureDisciplinaire.Models
{
    public class SanctionRequestModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string? Description { get; set; }
        public string? Details { get; set; } = null;
        public DateTime Request_Date { get; set; }
        public string? Type { get; set; }
        public int? FaultId { get; set; }
        public Fault? Fault { get; set; }
        public string? EmployeeId { get; set; }
        public string?  RequesterId { get; set; }
        public string? SupervisorId { get; set; } = null; // who's gonna vaidate it currently, by default it might be the requester just to keep  tracking and knowing who's gonna validate it now
  

            // Pour nouvelle faute
            public string? FaultTitle { get; set; }
            public string? FaultTitleAr { get; set; }
            public string? FaultType { get; set; }
            public bool? FaultIsValidated { get; set; }

        // Non utilisé ici mais peut servir si tu veux faire une vérification côté modèle

        public override string ToString()
        {
            return $"Id: {Id}, Description: {Description}, Request_Date: {Request_Date}, Details: {Details}, " +
                   $"Type: {Type}, FaultId: {FaultId}, EmployeeId: {EmployeeId}, RequesterId: {RequesterId}, " +
                   $"SupervisorId: {SupervisorId}, FaultTitle: {FaultTitle}, FaultTitleAr: {FaultTitleAr}, " +
                   $"FaultType: {FaultType}, FaultIsValidated: {FaultIsValidated}";
        }
    }
}
