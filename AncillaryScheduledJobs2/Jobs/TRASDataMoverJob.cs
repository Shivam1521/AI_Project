using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Quartz;
using AncillaryScheduledJobs2.Services;
using System;
using System.Threading.Tasks;

namespace AncillaryScheduledJobs2.Jobs
{
    [DisallowConcurrentExecution]
    public class TRASDataMoverJob : IJob
    {
        private readonly ILogger<TRASDataMoverJob> _logger;
        public IServiceProvider _services { get; }
        public TRASDataMoverJob(ILogger<TRASDataMoverJob> logger, IServiceProvider services)
        {
            _logger = logger;
            _services = services;
        }
        public async Task Execute(IJobExecutionContext context)
        {
            _logger.LogInformation("Task started TRASDataMoverJob");
            using (var scope = _services.CreateScope())
            {
                try
                {
                    var _dataMoverService = scope.ServiceProvider
                        .GetRequiredService<ITRASDataMoverService>();
                    await _dataMoverService.MoveTRASApplicationData();
                }
                catch (Exception e)
                {
                    _logger.LogError($"Error in TRASDataMoverJob :: {e.StackTrace }");
                }
            }
            _logger.LogInformation("Task completed TRASDataMoverJob");
        }
    }
}
