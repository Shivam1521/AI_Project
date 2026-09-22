using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NOAR.INFRA.Enums;
using NOAR.INFRA.Repo;
using NOAR.INFRA.Service;
using NOAR.INFRA.Utilities;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AncillaryScheduledJobs2.Jobs
{
    [DisallowConcurrentExecution]
    public class TRASRequirementDAMAutoApproveJob : IJob
    {
        private readonly ILogger<TRASRequirementDAMAutoApproveJob> _logger;
        public IServiceProvider _services { get; }

        public TRASRequirementDAMAutoApproveJob(ILogger<TRASRequirementDAMAutoApproveJob> logger, IServiceProvider services)
        {
            _logger = logger;
            _services = services;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            const string _methodName = "TRASRequirementDAMAutoApproveJob";
            _logger.LogInformation(UtilConstants.METHOD_ENTRY + _methodName);
            using (var scope = _services.CreateScope())
            {
                var _ancillaryService = scope.ServiceProvider
                     .GetRequiredService<IAncillaryService>();

                try
                {
                    _logger.LogInformation("Executed");
                    DateTime currentDate = DateTime.UtcNow.AddMinutes(UtilConstants.UTC_IST_TIME_GAP_MINUTE);
                    string formattedDate = currentDate.AddDays(1).ToString("dd/MM/yyyy");
                    string userId = ""; //system admin

                    bool status = await Task.Run(() => _ancillaryService.SyncTrasRequirementData(formattedDate, userId, (int)MarketType.DayAhead, true));
                    if (status)
                        _logger.LogInformation(_methodName + " executed successfully at " + currentDate);
                }
                catch (Exception ex)
                {
                    _logger.LogError("Error in " + _methodName + " :: " + ex.StackTrace + " :: " + ex.Message);
                }
            }
            _logger.LogInformation(UtilConstants.METHOD_EXIT + _methodName);
        }
    }
}
