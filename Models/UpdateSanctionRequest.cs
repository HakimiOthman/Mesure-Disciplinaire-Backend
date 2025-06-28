namespace MesureDisciplinaire.Models
{
    // Créez un nouveau fichier, par exemple SanctionRequestUpdateViewModel.cs
    public class UpdateSanctionRequest
    {
        public int Id { get; set; }
        public string?  Description { get; set; }
        public string? Type { get; set; }
        public DateTime Request_Date { get; set; } // Assurez-vous que le type correspond à ce que vous envoyez
        public int? FaultId { get; set; }
        public string? EmployeeId { get; set; }
        public string? RequesterId { get; set; }
        public string? LastValidatorId { get; set; }
        public string? Attachments { get; set; } // Si vous stockez le chemin/nom du fichier
        public string? ValidationLevel { get; set; }
        public bool? validate { get; set; }
        public bool? IsCancelled { get; set; }
        public IFormFile? File { get; set; } // Pour le fichier uploadé, si vous en envoyez un

        public override string ToString()
        {
            return $"Id: {Id}, Description: {Description}, Request_Date: {Request_Date}, " +
                   $"Type: {Type}, FaultId: {FaultId}, EmployeeId: {EmployeeId}, RequesterId: {RequesterId}, " +
                   $"LastValidatorId: {LastValidatorId}, Attachments: {Attachments}, ValidationLevel: {ValidationLevel}, " +
                   $"validate: {validate}, IsCancelled: {IsCancelled}";
        }
    }

}
