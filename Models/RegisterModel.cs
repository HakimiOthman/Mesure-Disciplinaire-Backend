using System.ComponentModel.DataAnnotations;

namespace MesureDisciplinaire.Models
{
    public record RegisterModel
    {
        [Required]
        public string Id { get; set; }
        public string? Cin { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string First_Name { get; set; }
        public string Last_Name { get; set; }
        public string? Gender { get; set; }
        public string? Tel { get; set; }
        public string? Adress { get; set; }
        public string? Department { get; set; }
        public string? Position { get; set; }
        public string? Site { get; set; }
        public string? BU { get; set; }

        public string? Role { get; set; } = "guest";




    }
}
