using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace MesureDisciplinaire.Entities
{
    public class RequestStatuses
    {

        public int SanctionId { get; set; }

        public string ValidatorId { get; set; }

        [ForeignKey("SanctionId")]
        public virtual SanctionRequest? Sanction { get; set; }

        [ForeignKey("ValidatorId")]
        public virtual User? Validator { get; set; }

        public DateTime Date { get; set; }


        public bool? Status { get; set; }  // true => valid ; false => refuse ; null => missed


        public string? Note { get; set; }
    }
}

