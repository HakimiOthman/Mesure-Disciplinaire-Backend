using MesureDisciplinaire.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace MesureDisciplinaire.Models
{
    public interface UserModel
    {
        public string Id { get; set; }
        public string? Email { get; set; }
        public string? Account_Status { get; set; }
        public string? EmployeeId { get; set; }
        public string? Role { get; set; }
        public string? photo { get; set; }
        public DateTime? CreationDate { get; set; }
        public bool? Deleted { get; set; }   
    }
}
