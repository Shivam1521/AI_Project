using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NOAR.INFRA.Enums;
using NOAR.INFRA.Models.DataModels;
using NOAR.INFRA.Repo;
using NOAR.INFRA.Service;
using NOAR.INFRA.Services;
using NOAR.INFRA.Utilities;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AncillaryScheduledJobs2.Jobs
{
    [DisallowConcurrentExecution]
    public class TRASRequirementRTMAutoApproveJob : IJob
    {
        private readonly ILogger<TRASRequirementRTMAutoApproveJob> _logger;
        public IServiceProvider _services { get; }

        public TRASRequirementRTMAutoApproveJob(ILogger<TRASRequirementRTMAutoApproveJob> logger, IServiceProvider services)
        {
            _logger = logger;
            _services = services;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            const string _methodName = "TRASRequirementRTMAutoApproveJob";
            _logger.LogInformation(UtilConstants.METHOD_ENTRY + _methodName);
            using (var scope = _services.CreateScope())
            {
                var _ancillaryService = scope.ServiceProvider
                     .GetRequiredService<IAncillaryService>();

                var _ancillaryActivityLogSvc = scope.ServiceProvider
                    .GetRequiredService<IAncillaryActivityLogService>();

                DateTime currentDate = DateTime.UtcNow.AddMinutes(UtilConstants.UTC_IST_TIME_GAP_MINUTE);
                
                //After 11 PM, next day data will get synced
                TimeSpan elevenPM = new TimeSpan(23, 0, 0); // 11:00 PM
                if (currentDate.TimeOfDay >= elevenPM)
                {
                    currentDate = currentDate.AddDays(1); // Increment the date by one day
                }

                TRASGeneralExceptionModel trasException = new TRASGeneralExceptionModel()
                {
                    ExecTime = DateFunctionalities.GetPrintLogTime(),
                    DateID = DateFunctionalities.getDateInNumberFormat(currentDate),
                    ExceptionType = $"ScheduledJob process {_methodName} initiated",
                    ExceptionMessage = _methodName + " - ScheduledJob process Initiated",
                    ExceptionCategoryID = (int)TrasGeneralExceptionEnum.RRAS_REQUIREMENT_SYNC_JOB
                };
                await _ancillaryActivityLogSvc.SaveTRASGeneralExecptionActivityLog(trasException);

                
                for (int i = 0; i < 2; i++)
                {
                    try
                    {
                        _logger.LogInformation("Executed");

                        string formattedDate = currentDate.ToString("dd/MM/yyyy");
                        string userId = ""; //system admin

                        bool status = await Task.Run(() => _ancillaryService.SyncTrasRequirementData(formattedDate, userId, (int)MarketType.RTM, true));
                        if (status)
                            _logger.LogInformation(_methodName + " executed successfully at " + currentDate);


                        TRASGeneralExceptionModel objTrasException = new TRASGeneralExceptionModel()
                        {
                            ExecTime = DateFunctionalities.GetPrintLogTime(),
                            DateID = DateFunctionalities.getDateInNumberFormat(currentDate),
                            ExceptionType = $"ScheduledJob process {_methodName} completed",
                            ExceptionMessage = _methodName + " - ScheduledJob process Success",
                            ExceptionCategoryID = (int)TrasGeneralExceptionEnum.RRAS_REQUIREMENT_SYNC_JOB
                        };
                        await _ancillaryActivityLogSvc.SaveTRASGeneralExecptionActivityLog(objTrasException);

                        break;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError("Error in " + _methodName + " :: " + ex.StackTrace + " :: " + ex.Message);
                        string exceptionMessage = $"{_methodName} - failed for RTM. Re trial no. - " + (i + 1).ToString() + " - " + ex.Message;

                        TRASGeneralExceptionModel fetchException = new TRASGeneralExceptionModel()
                        {
                            ExecTime = DateFunctionalities.GetPrintLogTime(),
                            DateID = DateFunctionalities.getDateInNumberFormat(currentDate),
                            ExceptionType = $"{_methodName} - failed for RTM. Re trial no. - " + (i + 1).ToString(),
                            ExceptionMessage = exceptionMessage,
                            ExceptionCategoryID = (int)TrasGeneralExceptionEnum.RRAS_REQUIREMENT_SYNC_JOB
                        };
                        await _ancillaryActivityLogSvc.SaveTRASGeneralExecptionActivityLog(fetchException);
                    }
                }

            }
            _logger.LogInformation(UtilConstants.METHOD_EXIT + _methodName);
        }
    }
}
