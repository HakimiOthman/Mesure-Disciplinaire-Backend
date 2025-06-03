using MesureDisciplinaire.Data;
using MesureDisciplinaire.Entities;
using MesureDisciplinaire.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MesureDisciplinaire.Services
{
    public class RequestTrackerService : BackgroundService
    {
        private readonly ILogger<RequestTrackerService> _logger;
        private readonly IServiceProvider _serviceProvider;

        public RequestTrackerService(ILogger<RequestTrackerService> logger, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    //CheckStatus();

                    //// Delay for a specific interval 
                    await Task.Delay(TimeSpan.FromMinutes(10), stoppingToken);
                }
                catch (Exception ex)
                {
                    //_logger.LogError(ex, "Error occurred while monitoring requests.");
                    //// retry delay in case of error
                    //await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
                }
            }
        }

        private async void CheckStatus()
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var sanctionRequestService = scope.ServiceProvider.GetRequiredService<ISanctionRequestService>();

                var requests = await sanctionRequestService.PendingRequests();

                foreach (var request in requests)
                {
                    var lastStatusDate = new DateTime();
                    if (request.Statuses is not null || request.Statuses.Count() != 0 )
                    {
                        var lastStatus = (request.Statuses.OrderByDescending(s => s.Date).FirstOrDefault());
                        if(lastStatus != null )
                        {
                            lastStatusDate = lastStatus.Date;
                        }
                    }
                    else
                    {
                        lastStatusDate = request.Request_Date;
                    }
                    if (DateTime.Now > lastStatusDate.AddHours(24))
                    {
                        var requestStatus = new RequestStatuses
                        {
                            //SanctionId = request.Id,
                            ValidatorId = request.LastValidatorId,
                            Date = DateTime.Now,
                        };
                        var result = await sanctionRequestService.AddRequestStatuses(requestStatus);
                        _logger.LogInformation("  Request {RequestId} has exceeded 24 hours since the last status date: {LastStatusDate} ", request.Id, lastStatusDate);

                    }
                    else
                    {
                        _logger.LogInformation("the request is okey  ");
                    }
                }
            }
        }

    }
}
