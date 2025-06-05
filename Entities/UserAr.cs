using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MesureDisciplinaire.Entities
{
    public class UserAr
    {
        [Key, MaxLength(36)]
        public string Id { get; set; }
        public string? First_Name { get; set; }
        public string? Last_Name { get; set; }
        public string? Address { get; set; }
        [ForeignKey("UserId")]
        [Key, MaxLength(36)]
        public string? UserId { get; set; }

        [JsonIgnore]
        public virtual User? user { get; set; }
    }
}
