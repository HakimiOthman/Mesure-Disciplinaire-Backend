using MesureDisciplinaire.Entities;

namespace MesureDisciplinaire.Models
{
    public class SanctionRequestModel
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public DateTime Request_Date { get; set; }
        public string Details { get; set; }
        public int? FaultId { get; set; }
        public Fault? Fault { get; set; }
        public string EmployeeId { get; set; }
        public string RequesterId { get; set; }
    }
}
