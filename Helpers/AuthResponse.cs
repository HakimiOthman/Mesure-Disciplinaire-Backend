namespace MesureDisciplinaire.Helpers
{
    public record AuthResponse
    {
        // for Response objects 
        public string Message {  get; set; }    
        public bool IsAuthenticated {  get; set; }
        public string Username { get; set; }
        public string Token { get; set; }
        public string Role { get; set; }
        public string EmployeeId { get; set; }  
        public DateTime ExpiresOn { get; set; }
        public string? Business_Unit { get; set; }  

    }
}
