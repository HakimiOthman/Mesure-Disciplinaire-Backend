namespace MesureDisciplinaire.Interfaces
{
    public interface IStatisticsService
    {
        public Task<int> GetTotalSanctionRequests();
        public Task<double> GetAverageDecisionTime();
        public Task<int> GetTotalEmployes();
        public Task<object> GetDailyRequestsPerPeriode(DateTime date1, DateTime date2);
        public Task<object> GetDailyRequestsPerPeriodePerBUs(DateTime date1, DateTime date2, string[] bus);
        public Task<object> GetTotalRequestByStatuses(bool? status);
        public Task<List<Dictionary<string, int>>> GetMonthlyDecisionCountsByStatus(int year);

    }
}
