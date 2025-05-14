namespace MesureDisciplinaire.Models
{
    public class EmployeeDetailsStatistics
    {
        public string Id { get; set; }
        public string CIN { get; set; }
        public string First_Name { get; set; }
        public string Last_Name { get; set; }

        public string Address { get; set; }
        public string Email { get; set; }

        public DateTime Hiring_Date { get; set; }
        public string Tel { get; set; }
        public string Status { get; set; }
        public string Contract_Type { get; set; }
        public string Position { get; set; }
        public string Segment { get; set; }
        public string? photo { get; set; }
        public int? requestsNumber { get; set; }
        public int? faultsNumber { get; set; }
    }
}
