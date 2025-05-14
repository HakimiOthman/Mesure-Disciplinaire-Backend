namespace MesureDisciplinaire.Helpers
{
    public class JwtToken
    {
        public string Key { get; set; }
        public string Issuer { get; set; }
        public string Audience {  get; set; }
        public double DurationInDay { get; set; }
    }
}
