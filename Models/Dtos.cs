namespace MesureDisciplinaire.Models
{
    public class Dtos
    {
        public class SanctionStatusUpdateDto
        {
            public bool Validate { get; set; }
            public bool IsCancelled { get; set; }
        }

        public class SanctionValidationDto : SanctionStatusUpdateDto
        {
            public bool Send { get; set; }
        }

        public class EpSanctionDto : SanctionValidationDto
        {
            public DateTime MeetingDate { get; set; }
        }

        public class CreateMeetingDto
        {
            public int SanctionId { get; set; }
            public string EmployeeId { get; set; } = string.Empty;
            public DateTime MeetingDate { get; set; }
            public string Description { get; set; } = string.Empty;
            public string? Status { get; set; }
            public string? Type { get; set; }
        }

    }
}
