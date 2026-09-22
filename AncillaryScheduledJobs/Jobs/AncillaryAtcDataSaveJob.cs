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

namespace AncillaryScheduledJobs.Jobs
{
    [DisallowConcurrentExecution]
    public class AncillaryAtcDataSaveJob : IJob
    {
        private readonly ILogger<AncillaryAtcDataSaveJob> _logger;
        public IServiceProvider _services { get; }

        public AncillaryAtcDataSaveJob(ILogger<AncillaryAtcDataSaveJob> logger, IServiceProvider services)
        {
            _logger = logger;
            _services = services;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            const string _methodName = "AncillaryAtcDataSave_ScheduledJob";
            _logger.LogInformation(UtilConstants.METHOD_ENTRY + _methodName);
            string currentRLDCName = string.Empty;
            //bool dispatchInitiated = false;
            using (var scope = _services.CreateScope())
            {
                var _kafkaRequestRepo = scope.ServiceProvider
                        .GetRequiredService<IKafkaRequestRepo>();
                var _ancillaryShortfallKafkaProducer = scope.ServiceProvider
                    .GetRequiredService<IKafkaProducer<TRASShortfallKafkaRequestModel>>();


                var _trasAncillaryRepo = scope.ServiceProvider
                    .GetRequiredService<ITRASAncillaryRepo>();
                var _ancillaryActivityLogSvc = scope.ServiceProvider
                    .GetRequiredService<IAncillaryActivityLogService>();
                var _configValueRepo = scope.ServiceProvider
                        .GetRequiredService<IConfigValueRepo>();
                var _timeblockService = scope.ServiceProvider
                    .GetRequiredService<ITimeblockService>();

                DateTime currentTime = DateTime.UtcNow.AddMinutes(UtilConstants.UTC_IST_TIME_GAP_MINUTE);
                int dateId = DateFunctionalities.getDateInNumberFormat(currentTime);

                try
                {
                    TimeSpan interval = currentTime.Subtract(currentTime.Date);
                    int intervalTime = interval.Hours * 100 + interval.Minutes;
                    int currentTimeBlock = 0;

                    //write request to kafka
                    string reqId = Guid.NewGuid().ToString();
                    //int prevRevNo = await Task.Run(() => _trasAncillaryRepo.GetAncillaryShortfallActiveRevision(dateId.ToString()));
                    string wbesPushEnabled = string.Empty;

                    //find dispatch date and timeblock
                    List<TimeBlocks> timeBlocks = await _timeblockService.GetAllTimeBlocks();

                    if (timeBlocks.Exists(x => intervalTime >= x.StartTimeInt && intervalTime <= x.EndTimeInt))
                    {
                        currentTimeBlock = timeBlocks.Where(x => intervalTime >= x.StartTimeInt && intervalTime <= x.EndTimeInt).Select(t => t.Id).FirstOrDefault();
                    }

                    TRASShortfallKafkaRequestModel asShortfallKafkaObject = new TRASShortfallKafkaRequestModel()
                    {
                        DateId = dateId,
                        ReqId = reqId,
                        TimeBlockID = currentTimeBlock,
                        Is_Manual = false,
                        TimeblockStartTime = timeBlocks.Where(x => x.Id == currentTimeBlock).Select(t => t.StartTime).FirstOrDefault()
                    };

                    //fetching activity's current status
                    List<TrasGenShortfallDataPullStatus> statusData  = await Task.Run(() => _trasAncillaryRepo.GetTrasATCWbesDataPullActivityStatus(dateId, currentTimeBlock, true));

                    // Check if the process for this block is already completed
                    bool isExcutionCompleted = statusData.Any(s => s.Status == 2 && s.IS_LATEST == 1);

                    if (isExcutionCompleted) // aborting status 9
                    {
                        TRASWbesAtcPullHistoryActivityModel atcPullData = new TRASWbesAtcPullHistoryActivityModel()
                        {
                            PullStatus = 9, 
                            DateId = dateId,
                            PullStartTime = DateFunctionalities.GetPrintLogTime(),
                            PullExecTimeBlockId = currentTimeBlock,
                            AtcFetchDateId = dateId,
                            CreatedBy = "SYSTEM ADMIN"
                        };
                        await Task.Run(() => _trasAncillaryRepo.UpsertTrasWbesAtcDataPullActivity(atcPullData));

                        if (currentTimeBlock != 93 && currentTimeBlock != 94 && currentTimeBlock != 95 && currentTimeBlock != 96)
                        {
                            //aborting the porcess
                            throw new Exception("The process for this block is already complete; hence, further processing is aborted.");
                        }

                    }
                    else // starting status 0
                    {
                        // Save activity log to Pull History table
                        TRASWbesAtcPullHistoryActivityModel atcPullData = new TRASWbesAtcPullHistoryActivityModel()
                        {
                            PullStatus = 0,
                            DateId = dateId,
                            PullStartTime = DateFunctionalities.GetPrintLogTime(),
                            PullExecTimeBlockId = currentTimeBlock,
                            AtcFetchDateId = dateId,
                            CreatedBy = "SYSTEM ADMIN"
                        };
                        asShortfallKafkaObject.CurrentDatePullId = await Task.Run(() => _trasAncillaryRepo.UpsertTrasWbesAtcDataPullActivity(atcPullData));
                    }


                    # region 95 and 96 block logic

                    if (currentTimeBlock == 93 && currentTimeBlock == 94 && currentTimeBlock == 95 || currentTimeBlock == 96)
                    {
                        int nextDayDateId = 0;
                        DateTime nextDayDate = DateFunctionalities.getDateInDateFormat(dateId, 0).AddDays(1);
                        nextDayDateId = DateFunctionalities.getDateInNumberFormat(nextDayDate);

                        List<TrasGenShortfallDataPullStatus> nextDateStatusData
                        = await Task.Run(() => _trasAncillaryRepo.GetTrasATCWbesDataPullActivityStatus(nextDayDateId, currentTimeBlock, false));

                        bool isNextDayExcutionCompleted = nextDateStatusData.Any(s => s.Status == 2 && s.IS_LATEST == 1);

                        if (isNextDayExcutionCompleted)// aborting status 9
                        {
                            TRASWbesAtcPullHistoryActivityModel nextDateShortfallData = new TRASWbesAtcPullHistoryActivityModel()
                            {
                                PullStatus = 9, 
                                DateId = dateId,
                                PullStartTime = DateFunctionalities.GetPrintLogTime(),
                                PullExecTimeBlockId = currentTimeBlock,
                                AtcFetchDateId = nextDayDateId,
                                CreatedBy = "SYSTEM ADMIN"

                            };
                            await Task.Run(() => _trasAncillaryRepo.UpsertTrasWbesAtcDataPullActivity(nextDateShortfallData));

                            throw new Exception("The process for this block is already complete; hence, further processing is aborted.");
                        }
                        else // starting status 0
                        {

                            TRASWbesAtcPullHistoryActivityModel nextDateShortfallData = new TRASWbesAtcPullHistoryActivityModel()
                            {
                                PullStatus = 0,
                                DateId = dateId,
                                PullStartTime = DateFunctionalities.GetPrintLogTime(),
                                PullExecTimeBlockId = currentTimeBlock,
                                AtcFetchDateId = nextDayDateId,
                                CreatedBy = "SYSTEM ADMIN"
                            };
                            asShortfallKafkaObject.NextDatePullId = await Task.Run(() => _trasAncillaryRepo.UpsertTrasWbesAtcDataPullActivity(nextDateShortfallData));
                        }

                    }
                    #endregion


                    //call producer
                    // Shortfall Dashboard
                    wbesPushEnabled = await Task.Run(() => _configValueRepo.GetConfigValueByKey("TRAS_WBES_PULL_CENTRAL"));
                    if (!string.IsNullOrEmpty(wbesPushEnabled) && wbesPushEnabled.ToLower() == "yes")
                    {
                        #region CENTRAL-WBES
                        currentRLDCName = "CENTRAL-WBES";
                        bool producedERLDC = await Task.Run(() => _ancillaryShortfallKafkaProducer.WriteMessage(asShortfallKafkaObject, UtilConstants.TOPIC_TRAS_WBES_ATC_DATA));
                        if (producedERLDC)
                        {
                            _logger.LogInformation(_methodName + " Writing dispatch request in Kafka completed for CENTRAL-WBES");
                            KafkaRequestModel kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.ExternalServices,
                                (int)KafkaRequestStatus.Initiated, UtilConstants.TOPIC_TRAS_WBES_ATC_DATA, Guid.Parse(reqId), "", reqId,
                                asShortfallKafkaObject, false);
                            await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));

                            //log success
                            TRASGeneralExceptionModel trasException = new TRASGeneralExceptionModel()
                            {
                                ExecTime = DateFunctionalities.GetPrintLogTime(),
                                DateID = dateId,
                                ExceptionType = $"ScheduledJob process {_methodName} initiated for CENTRAL-WBES",
                                ExceptionMessage = _methodName + " - ScheduledJob process Initiated for CENTRAL-WBES",
                                ExceptionCategoryID = (int)TrasGeneralExceptionEnum.TRAS_WBES_ATC_DATA_PULL_JOB
                            };
                            await _ancillaryActivityLogSvc.SaveTRASGeneralExecptionActivityLog(trasException);
                        }
                        #endregion
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError("Error in " + _methodName + " :: " + ex.StackTrace + " :: " + ex.Message);

                    //save into tras despatch exception table

                    TRASGeneralExceptionModel trasException = new TRASGeneralExceptionModel()
                    {
                        ExecTime = DateFunctionalities.GetPrintLogTime(),
                        DateID = dateId,
                        ExceptionType = string.IsNullOrEmpty(currentRLDCName) ? $"ScheduledJob process {_methodName} failed" : $"ScheduledJob process {_methodName} failed for - " + currentRLDCName,
                        ExceptionMessage = string.IsNullOrEmpty(currentRLDCName) ? _methodName + " - ScheduledJob process failed - " + ex.Message : _methodName + " - ScheduledJob process failed for - " + currentRLDCName + " - " + ex.Message,
                        ExceptionCategoryID = (int)TrasGeneralExceptionEnum.TRAS_WBES_ATC_DATA_PULL_JOB
                    };
                    await _ancillaryActivityLogSvc.SaveTRASGeneralExecptionActivityLog(trasException);
                }
            }
            _logger.LogInformation(UtilConstants.METHOD_EXIT + _methodName);
        }
    }
}
