using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MesureDisciplinaire.Entities
{
    public class Meeting
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int SanctionId { get; set; }
        [ForeignKey("SanctionId")]
        public virtual SanctionRequest? Sanction { get; set; }

        public int? DecisionId { get; set; }
        [ForeignKey("DecisionId")]
        public virtual Decision? Decision { get; set; }
        public DateTime Meeting_Date { get; set; }
        public string? Attachment { get; set; }
    }
}
