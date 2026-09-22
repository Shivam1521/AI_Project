using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Quartz;
using AncillaryScheduledJobs2.Services;
using System;
using System.Threading.Tasks;

namespace AncillaryScheduledJobs2.Jobs
{
    [DisallowConcurrentExecution]
    public class TRASGeneratorScheduleDataRemoveJob : IJob
    {
        private readonly ILogger<TRASGeneratorScheduleDataRemoveJob> _logger;
        public IServiceProvider _services { get; }
        public TRASGeneratorScheduleDataRemoveJob(ILogger<TRASGeneratorScheduleDataRemoveJob> logger, IServiceProvider services)
        {
            _logger = logger;
            _services = services;
        }
        public async Task Execute(IJobExecutionContext context)
        {
            _logger.LogInformation("Task started TRASGeneratorScheduleDataRemoveJob");
            using (var scope = _services.CreateScope())
            {
                try
                {
                    var _dataMoverService = scope.ServiceProvider
                        .GetRequiredService<ITRASDataMoverService>();
                    await _dataMoverService.TRASGeneratorScheduleDataRemoveService();
                }
                catch (Exception e)
                {
                    _logger.LogError($"Error in TRASGeneratorScheduleDataRemoveJob :: {e.StackTrace }");
                }
            }
            _logger.LogInformation("Task completed TRASGeneratorScheduleDataRemoveJob");
        }
    }
}
