using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MesureDisciplinaire.Entities
{
    public class Fault
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? Id { get; set; }
        public string? Title { get; set; }
        public string? TitleAr {  get; set; }
        public string? Type { get; set; }
        public bool? IsValidated { get; set; } = false;
    }
}

