using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NOAR.INFRA.Enums;
using NOAR.INFRA.Models.DataModels;
using NOAR.INFRA.Models.ViewModels;
using NOAR.INFRA.Repo;
using NOAR.INFRA.Service;
using NOAR.INFRA.Services;
using NOAR.INFRA.Utilities;
using Quartz;
using AncillaryScheduledJobs2.Repos;
using AncillaryScheduledJobs2.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AncillaryScheduledJobs2.Jobs
{
    [DisallowConcurrentExecution]
    public class TRASRequirementJobRTM : IJob
    {
        private readonly ILogger<TRASRequirementJobRTM> _logger;
        public IServiceProvider _services { get; }
        public TRASRequirementJobRTM(ILogger<TRASRequirementJobRTM> logger, IServiceProvider services)
        {
            _logger = logger;
            _services = services;
        }
        public async Task Execute(IJobExecutionContext context)
        {
            _logger.LogInformation("Samreen RTM Executed");
            using (var scope = _services.CreateScope())
            {
                var _emailService = scope.ServiceProvider
                    .GetRequiredService<ITRASEmailServices>();
                var _dateTimeService = scope.ServiceProvider
                    .GetRequiredService<IDateTimeService>();
                var _userRepo = scope.ServiceProvider
                    .GetRequiredService<IUserRepo>();
                var _trasRequirementService = scope.ServiceProvider
                     .GetRequiredService<ITRASRequirementService>();
                var _timeblockService = scope.ServiceProvider
                     .GetRequiredService<ITimeblockService>();

                try
                {
                    _logger.LogInformation("Executed");
                    List<User> nldcUserList = await Task.Run(() => _userRepo.GetNLDCAdminUsers());
                    DateTime currentDate = DateTime.UtcNow;
                    int currentDateId = DateFunctionalities.getDateInNumberFormat(currentDate);
                    int timeblockId = 0;
                    List<TimeBlocks> timeBlocks = await _timeblockService.GetAllTimeBlocks();
                    DateTime currentTime = DateTime.UtcNow.AddMinutes(UtilConstants.UTC_IST_TIME_GAP_MINUTE);
                    TimeSpan interval = currentTime.Subtract(currentTime.Date);
                    int intervalTime = interval.Hours * 100 + interval.Minutes;
                    if (timeBlocks.Exists(x => intervalTime >= x.StartTimeInt && intervalTime <= x.EndTimeInt))
                    {
                        timeblockId = timeBlocks.Where(x => intervalTime >= x.StartTimeInt && intervalTime <= x.EndTimeInt).Select(t => t.Id).FirstOrDefault();
                    }
                    List<TrasRequirementDataViewModel> trasRequirementDetailsForRTM = await Task.Run(() => _trasRequirementService.GetTrasRequirementData(currentDateId, (int)MarketType.RTM, timeblockId));

                    if (trasRequirementDetailsForRTM.Count == 0)
                    {
                        const string _methodName = "SendNLDCUserTrasRequirementReminderMailForRTM";
                        _logger.LogDebug(UtilConstants.METHOD_ENTRY + _methodName);
                        await Task.Run(() => _emailService.SendNLDCUserTrasRequirementReminderMailForRTM(nldcUserList, currentDateId, timeblockId));
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex.StackTrace);
                }
            }
        }
    }
}

