using MesureDisciplinaire.Data;
using MesureDisciplinaire.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MesureDisciplinaire.Services
{
    public class StatisticsService : IStatisticsService
    {
        private readonly DataDbContext _dbContext;
        public StatisticsService(DataDbContext dbContext)
        {
            this._dbContext = dbContext;
        }

        public async Task<int> GetTotalSanctionRequests()
        {
            return await _dbContext.SanctionRequests.CountAsync();
        }
        public async Task<int> GetTotalEmployes()
        {
            return await _dbContext.Users.CountAsync();
        }
        public async Task<double> GetAverageDecisionTime()
        {
            var requestsWithDecision = await _dbContext.SanctionRequests
                .Include(sr => sr.Decision)
                .Where(sr => sr.Decision != null)
                .ToListAsync();

            if (requestsWithDecision.Count == 0)
            {
                return 0;
            }

            var decisionTimes = requestsWithDecision
                .Select(sr =>
                {
                    if (sr.Decision.Decision_Date.HasValue)
                    {
                        return (sr.Decision.Decision_Date.Value - sr.Request_Date).TotalDays;
                    }
                    return 0; // Default value if Decision_Date is null
                })
                .ToList();

            double averageDecisionTime = decisionTimes.Average();

            return averageDecisionTime;
        }
        public async Task<object> GetDailyRequestsPerPeriode( DateTime date1 , DateTime date2)
        {
            var result = await  _dbContext.SanctionRequests
                .Where(sr => sr.Request_Date >= date1 && sr.Request_Date <= date2)
                .GroupBy( sr => sr.Request_Date )
                .Select(
                    g => new
                    {
                        date = g.Key,
                        requestNumber = g.Count()
                    }
                )
                .ToListAsync();

            return result; 
        }

        public async Task<object> GetDailyRequestsPerPeriodePerBUs(DateTime date1, DateTime date2, string[] bus)
        {
            var results = new Dictionary<string, object>();
            foreach (string s in bus)
            {
                var result = await _dbContext.SanctionRequests
                 .Where(sr => sr.Request_Date >= date1 && sr.Request_Date <= date2 && sr.Employee.Business_Unit == s)
                 .GroupBy(sr => sr.Request_Date)
                 .Select(
                     g => new
                     {
                         date = g.Key,
                         requestNumber = g.Count()
                     }
                 )
                 .ToListAsync();

                results[s] = result;
            }

                    return results;

        }
        
        public async Task<object> GetTotalRequestByStatuses( bool? status )
        {
            var result = await _dbContext.SanctionRequests
                .Where(sr => sr.validate == status)
                .CountAsync();

            return result;

        }

        public async Task<List<Dictionary<string, int>>> GetMonthlyDecisionCountsByStatus(int year)
        {
            var results = new List<Dictionary<string, int>>();

            for (int month = 1; month <= 12; month++)
            {
                var startDate = new DateTime(year, month, 1);
                var endDate = startDate.AddMonths(1).AddTicks(-1);

                var decisionCounts = await _dbContext.Decisions
                    .Where(d => d.Decision_Date >= startDate && d.Decision_Date <= endDate)
                    .GroupBy(d => d.EmployeeNewStatus)
                    .Select(g => new { Type = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(g => g.Type, g => g.Count);

                results.Add(decisionCounts);
            }

            return results;
        }

    }
}
