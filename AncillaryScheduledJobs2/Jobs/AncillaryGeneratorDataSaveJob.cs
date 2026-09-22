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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AncillaryScheduledJobs2.Jobs
{
    [DisallowConcurrentExecution]
    public class AncillaryGeneratorDataSaveJob : IJob
    {
        private readonly ILogger<AncillaryGeneratorDataSaveJob> _logger;
        public IServiceProvider _services { get; }

        public AncillaryGeneratorDataSaveJob(ILogger<AncillaryGeneratorDataSaveJob> logger, IServiceProvider services)
        {
            _logger = logger;
            _services = services;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            const string _methodName = "AncillaryGeneratorDataSave_ScheduledJob";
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
                        TimeblockStartTime = timeBlocks.Where(x => x.Id == currentTimeBlock).Select(t => t.StartTime).FirstOrDefault()
                    };

                    //fetching activity's current status
                    List<TrasGenShortfallDataPullStatus> statusData
                        = await Task.Run(() => _trasAncillaryRepo.GetTrasGeneratorShortfallDataPullActivityStatus(dateId, currentTimeBlock,true));

                    // Check if the process for this block is already completed
                    bool isExcutionCompleted = statusData.Any(s => s.Status == 2 && s.IS_LATEST == 1);

                    if (isExcutionCompleted)
                    {
                        TRASGeneratorShortfallPullHistoryActivityModel shortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                        {
                            PullStatus = 9, // aborting
                            DateId = dateId,
                            PullStartTime = DateFunctionalities.GetPrintLogTime(),
                            PullExecTimeBlockId = currentTimeBlock
                        };
                        await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(shortfallData));

                        if (currentTimeBlock != 95 && currentTimeBlock != 96)
                        {
                            //aborting the porcess
                            throw new Exception("The process for this block is already complete; hence, further processing is aborted.");
                        }
                       
                    }
                    else
                    {
                        // Save activity log to Pull History table
                        TRASGeneratorShortfallPullHistoryActivityModel shortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                        {
                            PullStatus = 0,
                            DateId = dateId,
                            PullStartTime = DateFunctionalities.GetPrintLogTime(),
                            PullExecTimeBlockId = currentTimeBlock
                        };
                        asShortfallKafkaObject.CurrentDatePullId = await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(shortfallData));
                    }

                    if (currentTimeBlock == 95 || currentTimeBlock == 96)
                    {
                        int nextDayDateId = 0;
                        DateTime nextDayDate = DateFunctionalities.getDateInDateFormat(dateId, 0).AddDays(1);
                        nextDayDateId = DateFunctionalities.getDateInNumberFormat(nextDayDate);

                        List<TrasGenShortfallDataPullStatus> nextDateStatusData
                        = await Task.Run(() => _trasAncillaryRepo.GetTrasGeneratorShortfallDataPullActivityStatus(nextDayDateId, currentTimeBlock,false));

                        bool isNextDayExcutionCompleted = nextDateStatusData.Any(s => s.Status == 2 && s.IS_LATEST == 1);

                        if (isNextDayExcutionCompleted)
                        {
                            TRASGeneratorShortfallPullHistoryActivityModel nextDateShortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                            {
                                PullStatus = 9, // aborting
                                DateId = nextDayDateId,
                                PullStartTime = DateFunctionalities.GetPrintLogTime(),
                                PullExecTimeBlockId = currentTimeBlock
                            };
                            await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(nextDateShortfallData));

                            throw new Exception("The process for this block is already complete; hence, further processing is aborted.");
                        }
                        else
                        {

                            TRASGeneratorShortfallPullHistoryActivityModel nextDateShortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                            {
                                PullStatus = 0,
                                DateId = nextDayDateId,
                                PullStartTime = DateFunctionalities.GetPrintLogTime(),
                                PullExecTimeBlockId = currentTimeBlock
                            };
                            asShortfallKafkaObject.NextDatePullId = await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(nextDateShortfallData));
                        }

                    }

                    //call producer
                    // Shortfall Dashboard
                    wbesPushEnabled = await Task.Run(() => _configValueRepo.GetConfigValueByKey("TRAS_WBES_PULL_CENTRAL"));
                    if (!string.IsNullOrEmpty(wbesPushEnabled) && wbesPushEnabled.ToLower() == "yes")
                    {
                        #region CENTRAL-WBES
                        currentRLDCName = "CENTRAL-WBES";
                        bool producedERLDC = await Task.Run(() => _ancillaryShortfallKafkaProducer.WriteMessage(asShortfallKafkaObject, UtilConstants.TOPIC_TRAS_CENTRAL_WBES_GENERATOR_DATA));
                        if (producedERLDC)
                        {
                            _logger.LogInformation(_methodName + " Writing dispatch request in Kafka completed for CENTRAL-WBES");
                            KafkaRequestModel kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.ExternalServices,
                                (int)KafkaRequestStatus.Initiated, UtilConstants.TOPIC_TRAS_CENTRAL_WBES_GENERATOR_DATA, Guid.Parse(reqId), "", reqId,
                                asShortfallKafkaObject, false);
                            await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));

                            //log success
                            TRASGeneralExceptionModel trasException = new TRASGeneralExceptionModel()
                            {
                                ExecTime = DateFunctionalities.GetPrintLogTime(),
                                DateID = dateId,
                                ExceptionType = $"ScheduledJob process {_methodName} initiated for CENTRAL-WBES",
                                ExceptionMessage = _methodName + " - ScheduledJob process Initiated for CENTRAL-WBES",
                                ExceptionCategoryID = (int)TrasGeneralExceptionEnum.SHORTFALL_PULL_JOB
                            };
                            await _ancillaryActivityLogSvc.SaveTRASGeneralExecptionActivityLog(trasException);
                        }
                        #endregion
                    }
                    else
                    {
                        //#region ERLDC
                        //currentRLDCName = "ERLDC";
                        //bool producedERLDC = await Task.Run(() => _ancillaryShortfallKafkaProducer.WriteMessage(asShortfallKafkaObject, UtilConstants.TOPIC_TRAS_ERLDC_GENERATOR_DATA));
                        //if (producedERLDC)
                        //{
                        //    _logger.LogInformation(_methodName + " Writing dispatch request in Kafka completed for ERLDC");
                        //    KafkaRequestModel kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.ExternalServices,
                        //        (int)KafkaRequestStatus.Initiated, UtilConstants.TOPIC_TRAS_ERLDC_GENERATOR_DATA, Guid.Parse(reqId), "", reqId,
                        //        asShortfallKafkaObject, false);
                        //    await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));

                        //    //log success
                        //    TRASGeneralExceptionModel trasException = new TRASGeneralExceptionModel()
                        //    {
                        //        ExecTime = DateFunctionalities.GetPrintLogTime(),
                        //        DateID = dateId,
                        //        ExceptionType = $"ScheduledJob process {_methodName} initiated for ERLDC",
                        //        ExceptionMessage = _methodName + " - ScheduledJob process Initiated for ERLDC",
                        //        ExceptionCategoryID = (int)TrasGeneralExceptionEnum.SHORTFALL_PULL_JOB
                        //    };
                        //    await _ancillaryActivityLogSvc.SaveTRASGeneralExecptionActivityLog(trasException);
                        //}
                        //#endregion
                        //#region WRLDC
                        //currentRLDCName = "WRLDC";
                        //bool producedWRLDC = await Task.Run(() => _ancillaryShortfallKafkaProducer.WriteMessage(asShortfallKafkaObject, UtilConstants.TOPIC_TRAS_WRLDC_GENERATOR_DATA));
                        //if (producedWRLDC)
                        //{
                        //    _logger.LogInformation(_methodName + " Writing dispatch request in Kafka completed for WRLDC");
                        //    KafkaRequestModel kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.ExternalServices,
                        //        (int)KafkaRequestStatus.Initiated, UtilConstants.TOPIC_TRAS_WRLDC_GENERATOR_DATA, Guid.Parse(reqId), "", reqId,
                        //        asShortfallKafkaObject, false);
                        //    await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));

                        //    //log success
                        //    TRASGeneralExceptionModel trasException = new TRASGeneralExceptionModel()
                        //    {
                        //        ExecTime = DateFunctionalities.GetPrintLogTime(),
                        //        DateID = dateId,
                        //        ExceptionType = $"ScheduledJob process {_methodName} initiated for WRLDC",
                        //        ExceptionMessage = _methodName + " - ScheduledJob process Initiated for WRLDC",
                        //        ExceptionCategoryID = (int)TrasGeneralExceptionEnum.SHORTFALL_PULL_JOB
                        //    };
                        //    await _ancillaryActivityLogSvc.SaveTRASGeneralExecptionActivityLog(trasException);
                        //}
                        //#endregion
                        //#region NRLDC
                        //currentRLDCName = "NRLDC";
                        //bool producedNRLDC = await Task.Run(() => _ancillaryShortfallKafkaProducer.WriteMessage(asShortfallKafkaObject, UtilConstants.TOPIC_TRAS_NRLDC_GENERATOR_DATA));
                        //if (producedNRLDC)
                        //{
                        //    _logger.LogInformation(_methodName + " Writing dispatch request in Kafka completed for NRLDC");
                        //    KafkaRequestModel kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.ExternalServices,
                        //        (int)KafkaRequestStatus.Initiated, UtilConstants.TOPIC_TRAS_NRLDC_GENERATOR_DATA, Guid.Parse(reqId), "", reqId,
                        //        asShortfallKafkaObject, false);
                        //    await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));

                        //    //log success
                        //    TRASGeneralExceptionModel trasException = new TRASGeneralExceptionModel()
                        //    {
                        //        ExecTime = DateFunctionalities.GetPrintLogTime(),
                        //        DateID = dateId,
                        //        ExceptionType = $"ScheduledJob process {_methodName} initiated for NRLDC",
                        //        ExceptionMessage = _methodName + " - ScheduledJob process Initiated for NRLDC",
                        //        ExceptionCategoryID = (int)TrasGeneralExceptionEnum.SHORTFALL_PULL_JOB
                        //    };
                        //    await _ancillaryActivityLogSvc.SaveTRASGeneralExecptionActivityLog(trasException);
                        //}
                        //#endregion
                        //#region SRLDC
                        //currentRLDCName = "SRLDC";
                        //bool producedSRLDC = await Task.Run(() => _ancillaryShortfallKafkaProducer.WriteMessage(asShortfallKafkaObject, UtilConstants.TOPIC_TRAS_SRLDC_GENERATOR_DATA));
                        //if (producedSRLDC)
                        //{
                        //    _logger.LogInformation(_methodName + " Writing dispatch request in Kafka completed for SRLDC");
                        //    KafkaRequestModel kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.ExternalServices,
                        //        (int)KafkaRequestStatus.Initiated, UtilConstants.TOPIC_TRAS_SRLDC_GENERATOR_DATA, Guid.Parse(reqId), "", reqId,
                        //        asShortfallKafkaObject, false);
                        //    await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));

                        //    //log success
                        //    TRASGeneralExceptionModel trasException = new TRASGeneralExceptionModel()
                        //    {
                        //        ExecTime = DateFunctionalities.GetPrintLogTime(),
                        //        DateID = dateId,
                        //        ExceptionType = $"ScheduledJob process {_methodName} initiated for SRLDC",
                        //        ExceptionMessage = _methodName + " - ScheduledJob process Initiated for SRLDC",
                        //        ExceptionCategoryID = (int)TrasGeneralExceptionEnum.SHORTFALL_PULL_JOB
                        //    };
                        //    await _ancillaryActivityLogSvc.SaveTRASGeneralExecptionActivityLog(trasException);
                        //}
                        //#endregion
                        //#region NERLDC
                        //currentRLDCName = "NERLDC";
                        //bool producedNERLDC = await Task.Run(() => _ancillaryShortfallKafkaProducer.WriteMessage(asShortfallKafkaObject, UtilConstants.TOPIC_TRAS_NERLDC_GENERATOR_DATA));
                        //if (producedNERLDC)
                        //{
                        //    _logger.LogInformation(_methodName + " Writing dispatch request in Kafka completed for NERLDC");
                        //    KafkaRequestModel kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.ExternalServices,
                        //        (int)KafkaRequestStatus.Initiated, UtilConstants.TOPIC_TRAS_NERLDC_GENERATOR_DATA, Guid.Parse(reqId), "", reqId,
                        //        asShortfallKafkaObject, false);
                        //    await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));

                        //    //log success
                        //    TRASGeneralExceptionModel trasException = new TRASGeneralExceptionModel()
                        //    {
                        //        ExecTime = DateFunctionalities.GetPrintLogTime(),
                        //        DateID = dateId,
                        //        ExceptionType = $"ScheduledJob process {_methodName} initiated for NERLDC",
                        //        ExceptionMessage = _methodName + " - ScheduledJob process Initiated for NERLDC",
                        //        ExceptionCategoryID = (int)TrasGeneralExceptionEnum.SHORTFALL_PULL_JOB
                        //    };
                        //    await _ancillaryActivityLogSvc.SaveTRASGeneralExecptionActivityLog(trasException);
                        //}
                        //#endregion
                    }

                    // End Shortfall Dashboard

                    #region Generartor Flag Pull
                    //bool producedGenFlagPull = await Task.Run(() => _ancillaryShortfallKafkaProducer.WriteMessage(asShortfallKafkaObject, UtilConstants.TOPIC_TRAS_GENERATORS_FLAGS_DATA_PULL));
                    //if (producedGenFlagPull)
                    //{
                    //    _logger.LogInformation(_methodName + " Writing dispatch request in Kafka completed for Generartor Flag Pull");
                    //    KafkaRequestModel kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.ExternalServices,
                    //        (int)KafkaRequestStatus.Initiated, UtilConstants.TOPIC_TRAS_GENERATORS_FLAGS_DATA_PULL, Guid.Parse(reqId), "", reqId,
                    //        asShortfallKafkaObject, false);
                    //    await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));

                    //    //log success
                    //    TRASGeneralExceptionModel trasException = new TRASGeneralExceptionModel()
                    //    {
                    //        ExecTime = DateFunctionalities.GetPrintLogTime(),
                    //        DateID = dateId,
                    //        ExceptionType = $"ScheduledJob process {_methodName} initiated for Generartor Flag Pull",
                    //        ExceptionMessage = _methodName + " - ScheduledJob process Initiated for Generartor Flag Pull",
                    //        ExceptionCategoryID = (int)TrasGeneralExceptionEnum.SHORTFALL_PULL_JOB
                    //    };
                    //    await _ancillaryActivityLogSvc.SaveTRASGeneralExecptionActivityLog(trasException);
                    //}
                    #endregion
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
                        ExceptionCategoryID = (int)TrasGeneralExceptionEnum.SHORTFALL_PULL_JOB
                    };
                    await _ancillaryActivityLogSvc.SaveTRASGeneralExecptionActivityLog(trasException);
                }
            }
            _logger.LogInformation(UtilConstants.METHOD_EXIT + _methodName);
        }
    }
}
