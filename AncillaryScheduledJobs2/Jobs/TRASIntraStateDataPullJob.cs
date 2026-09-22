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
    public class TRASIntraStateDataPullJob : IJob
    {
        private readonly ILogger<TRASIntraStateDataPullJob> _logger;
        public IServiceProvider _services { get; }
        public TRASIntraStateDataPullJob(ILogger<TRASIntraStateDataPullJob> logger, IServiceProvider services)
        {
            _logger = logger;
            _services = services;
        }
        public async Task Execute(IJobExecutionContext context)
        {
            const string _methodName = "TRASIntraStateDataPullJob";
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
                    int prevRevNo = await Task.Run(() => _trasAncillaryRepo.GetIntraStateDataActiveRevision(dateId.ToString()));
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
                        RevisionNo = prevRevNo + 1,
                        TimeBlockID = currentTimeBlock
                    };

                    //fetching activity's current status
                    //List<TrasGenShortfallDataPullStatus> statusData
                    //    = await Task.Run(() => _trasAncillaryRepo.GetTrasGeneratorShortfallDataPullActivityStatus(dateId, currentTimeBlock));

                    // Check if the process for this block is already completed
                    //bool isExcutionCompleted = statusData.Any(s => s.Status == 2);
                    //if (isExcutionCompleted)
                    if(false)
                    {
                        //TRASGeneratorShortfallPullHistoryActivityModel shortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                        //{
                        //    PullStatus = 9, // aborting
                        //    DateId = dateId,
                        //    PullStartTime = DateFunctionalities.GetPrintLogTime(),
                        //    RevisionNo = prevRevNo + 1,
                        //    PullExecTimeBlockId = currentTimeBlock
                        //};
                        //await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(shortfallData));
                        ////aborting the porcess
                        //throw new Exception("The process for this block is already complete; hence, further processing is aborted.");
                    }
                    else
                    {
                        // Save activity log to Pull History table
                        TRASGeneratorShortfallPullHistoryActivityModel shortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                        {
                            PullStatus = 0,
                            DateId = dateId,
                            PullStartTime = DateFunctionalities.GetPrintLogTime(),
                            RevisionNo = prevRevNo + 1,
                            PullExecTimeBlockId = currentTimeBlock,
                            Pull_Type = 2
                        };
                        asShortfallKafkaObject.CurrentDatePullId = await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(shortfallData));

                        if (currentTimeBlock == 95 || currentTimeBlock == 96)
                        {
                            int nextDayDateId = 0;
                            DateTime nextDayDate = DateFunctionalities.getDateInDateFormat(dateId, 0).AddDays(1);
                            nextDayDateId = DateFunctionalities.getDateInNumberFormat(nextDayDate);

                            TRASGeneratorShortfallPullHistoryActivityModel nextDateShortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                            {
                                PullStatus = 0,
                                DateId = nextDayDateId,
                                PullStartTime = DateFunctionalities.GetPrintLogTime(),
                                RevisionNo = prevRevNo + 1,
                                PullExecTimeBlockId = currentTimeBlock,
                                Pull_Type = 2
                            };
                            asShortfallKafkaObject.NextDatePullId = await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(nextDateShortfallData));
                        }
                    }

                    //call producer
                    // Shortfall Dashboard
                    //wbesPushEnabled = await Task.Run(() => _configValueRepo.GetConfigValueByKey("TRAS_WBES_PULL_CENTRAL"));
                    //if (!string.IsNullOrEmpty(wbesPushEnabled) && wbesPushEnabled.ToLower() == "yes")
                    if (true)
                    {
                        #region CENTRAL-WBES
                        currentRLDCName = "INTRA-STATE-NLDC-DATA";
                        bool produced = await Task.Run(() => _ancillaryShortfallKafkaProducer.WriteMessage(asShortfallKafkaObject, UtilConstants.TOPIC_TRAS_INTRA_STATE_NLDC_GENERATOR_DATA));
                        if (produced)
                        {
                            _logger.LogInformation(_methodName + " Writing dispatch request in Kafka completed for INTRA-STATE-NLDC-DATA");
                            KafkaRequestModel kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.ExternalServices,
                                (int)KafkaRequestStatus.Initiated, UtilConstants.TOPIC_TRAS_INTRA_STATE_NLDC_GENERATOR_DATA, Guid.Parse(reqId), "", reqId,
                                asShortfallKafkaObject, false);
                            await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));

                            //log success
                            TRASGeneralExceptionModel trasException = new TRASGeneralExceptionModel()
                            {
                                ExecTime = DateFunctionalities.GetPrintLogTime(),
                                DateID = dateId,
                                ExceptionType = $"ScheduledJob process {_methodName} initiated for INTRA-STATE-NLDC-DATA",
                                ExceptionMessage = _methodName + " - ScheduledJob process Initiated for INTRA-STATE-NLDC-DATA",
                                ExceptionCategoryID = (int)TrasGeneralExceptionEnum.INTRA_STATE_DATA_PULL_JOB
                            };
                            await _ancillaryActivityLogSvc.SaveTRASGeneralExecptionActivityLog(trasException);
                        }
                        #endregion
                    }
                    else
                    {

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
                        ExceptionType = string.IsNullOrEmpty(currentRLDCName) ? $"ScheduledJob process {_methodName} failed"
                                            : $"ScheduledJob process {_methodName} failed for - " + currentRLDCName,
                        ExceptionMessage = string.IsNullOrEmpty(currentRLDCName) ? _methodName + " - ScheduledJob process failed - " + ex.Message
                                            : _methodName + " - ScheduledJob process failed for - " + currentRLDCName + " - " + ex.Message,
                        ExceptionCategoryID = (int)TrasGeneralExceptionEnum.INTRA_STATE_DATA_PULL_JOB
                    };
                    await _ancillaryActivityLogSvc.SaveTRASGeneralExecptionActivityLog(trasException);
                }
            }
            _logger.LogInformation(UtilConstants.METHOD_EXIT + _methodName);
        }
    }
}
