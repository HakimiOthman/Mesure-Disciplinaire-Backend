using MesureDisciplinaire.Interfaces;
using MesureDisciplinaire.Services;
using Microsoft.AspNetCore.Mvc;

namespace MesureDisciplinaire.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatisticsController : ControllerBase
    {
        private readonly IStatisticsService _statisticsService;

        public StatisticsController(IStatisticsService statisticsService)
        {
            _statisticsService = statisticsService;
        }

        [HttpGet]
        public async Task<IActionResult> GetRecords()
        {
            return Ok(new
            {
                totalSanctionRequests = await _statisticsService.GetTotalSanctionRequests(),
                totalEmployees = await _statisticsService.GetTotalEmployes(),
                avgDecisionTime = await _statisticsService.GetAverageDecisionTime(),

            });
        }

        [HttpGet("dailyRequestsPerPeriode")]
        public async Task<IActionResult> GetDailyRequestsPerPeriode( DateTime date1 , DateTime date2 )
        {
            var output = await _statisticsService.GetDailyRequestsPerPeriode(date1, date2);
            if( output == null )
            {
                return NotFound();
            }
            return Ok( output ); 
        }

        [HttpGet("dailyRequestsPerPeriodePerBUs")]
        public async Task<IActionResult> GetDailyRequestsPerPeriodePerBUs(DateTime date1, DateTime date2, [FromQuery] string[] bus)
        {
            var output = await _statisticsService.GetDailyRequestsPerPeriodePerBUs(date1, date2, bus);
            if (output == null)
            {
                return NotFound();
            }
            return Ok(output);
        }

        [HttpGet("getTotalRequestByStatuses")]
        public async Task<IActionResult> GetTotalRequestByStatuses()
        {
            return Ok(new
            {
                accepted = await _statisticsService.GetTotalRequestByStatuses(true),
                refused = await _statisticsService.GetTotalRequestByStatuses(false),
                penfding = await _statisticsService.GetTotalRequestByStatuses(null),

            });
        }

        [HttpGet("getMonthlyDecisionCountsByStatus")]
        public async Task<IActionResult> GetMonthlyDecisionCountsByStatus( int year )
        {
            var result = await _statisticsService.GetMonthlyDecisionCountsByStatus(year);
            return Ok( result);
        }
    }
}
