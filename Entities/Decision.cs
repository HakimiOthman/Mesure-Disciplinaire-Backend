using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MesureDisciplinaire.Entities
{

    public class Decision
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int SanctionId { get; set; }

        [ForeignKey("SanctionId")]
        public virtual SanctionRequest? Sanction { get; set; }

        public string? EmployeeNewStatus { get; set; } = string.Empty;

        public DateTime? Decision_Date { get; set; }

        public string? Attachment { get; set; }

        public int? MeetingId { get; set; }

        [ForeignKey("MeetingId")]
        public virtual Meeting? Meeting { get; set; }
        public override string ToString()
        {

            return $"Id: {Id}, SanctionId: {SanctionId}, EmployeeNewStatus: {EmployeeNewStatus}, " +
                   $"Decision_Date: {Decision_Date}, Attachment: {Attachment}, MeetingId: {MeetingId}";

        }
    }

}
