using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NOAR.INFRA.Enums;
using NOAR.INFRA.Models.DataModels;
using NOAR.INFRA.Repo;
using NOAR.INFRA.Service;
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
    public class TRASRequirementJobDAM : IJob
    {
        private readonly ILogger<TRASRequirementJobDAM> _logger;
        public IServiceProvider _services { get; }
        public TRASRequirementJobDAM(ILogger<TRASRequirementJobDAM> logger, IServiceProvider services)
        {
            _logger = logger;
            _services = services;
        }
        public async Task Execute(IJobExecutionContext context)
        {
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
                try
                {
                    _logger.LogInformation("Executed");
                    List<User> nldcUserList = await Task.Run(() => _userRepo.GetNLDCAdminUsers());
                    DateTime date = DateTime.UtcNow.AddMinutes(UtilConstants.UTC_IST_TIME_GAP_MINUTE);
                    int currentDatePlusOneId = DateFunctionalities.getDateInNumberFormat(date.AddDays(1));
                    int timeblockId = 0;
                    List<TrasRequirementDataViewModel> trasRequirementDetailsForDAM = await Task.Run(() => _trasRequirementService.GetTrasRequirementData(currentDatePlusOneId, (int)MarketType.DayAhead, timeblockId));
                    if (trasRequirementDetailsForDAM.Count == 0)
                    {
                        const string _methodName = "SendNLDCUserTrasRequirementReminderMailForDAM";
                        _logger.LogDebug(UtilConstants.METHOD_ENTRY + _methodName);
                        await Task.Run(() => _emailService.SendNLDCUserTrasRequirementReminderMailForDAM(nldcUserList, currentDatePlusOneId));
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
