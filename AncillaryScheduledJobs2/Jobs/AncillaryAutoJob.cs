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
    public class AncillaryAutoJob : IJob
    {
        private readonly ILogger<AncillaryAutoJob> _logger;
        public IServiceProvider _services { get; }

        public AncillaryAutoJob(ILogger<AncillaryAutoJob> logger, IServiceProvider services)
        {
            _logger = logger;
            _services = services;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            const string _methodName = "AncillaryAuto_ScheduledJob";
            _logger.LogInformation(UtilConstants.METHOD_ENTRY + _methodName);
            TRASDispatchDashboardActivityModel trasDispatchData = new TRASDispatchDashboardActivityModel();

            //bool dispatchInitiated = false;
            using (var scope = _services.CreateScope())
            {
                var _kafkaRequestRepo = scope.ServiceProvider
                        .GetRequiredService<IKafkaRequestRepo>();
                var _dispatchProcessKafkaProducer = scope.ServiceProvider
                    .GetRequiredService<IKafkaProducer<TRASDespatchKafkaRequestModel>>();
                var _timeblockService = scope.ServiceProvider
                    .GetRequiredService<ITimeblockService>();
                
                var _trasAncillaryRepo = scope.ServiceProvider
                    .GetRequiredService<ITRASAncillaryRepo>();
                var _ancillaryActivityLogSvc = scope.ServiceProvider
                    .GetRequiredService<IAncillaryActivityLogService>();

                var _ancillaryShortfallKafkaProducer = scope.ServiceProvider
                    .GetRequiredService<IKafkaProducer<TRASShortfallKafkaRequestModel>>();

                try
                {
                    string reqId = Guid.NewGuid().ToString();
                    //find dispatch date and timeblock
                    List<TimeBlocks> timeBlocks = await _timeblockService.GetAllTimeBlocks();
                    DateTime currentTime = DateTime.UtcNow.AddMinutes(UtilConstants.UTC_IST_TIME_GAP_MINUTE);
                    TimeSpan interval = currentTime.Subtract(currentTime.Date);
                    int intervalTime = interval.Hours * 100 + interval.Minutes;
                    if (timeBlocks.Exists(x => intervalTime >= x.StartTimeInt && intervalTime <= x.EndTimeInt))
                    {
                        int currentTimeBlock = timeBlocks.Where(x => intervalTime >= x.StartTimeInt && intervalTime <= x.EndTimeInt).Select(t => t.Id).FirstOrDefault();
                        int dispatchTimeBlock;
                        int dispatchDateId = DateFunctionalities.getDateInNumberFormat(currentTime);
                        if (currentTimeBlock + 2 > 96)
                        {
                            dispatchTimeBlock = (currentTimeBlock + 2) - 96;
                            dispatchDateId = DateFunctionalities.getDateInNumberFormat(currentTime.AddHours(1));
                        }
                        else
                        {
                            dispatchTimeBlock = currentTimeBlock + 2;
                        }

                        _logger.LogInformation(_methodName + " Date: " + dispatchDateId + ", TimeBlock: " + dispatchTimeBlock);

                        //check data available for dispatch
                        TRASDespatchViewModel dispatchRequirement = new TRASDespatchViewModel();
                        dispatchRequirement = await Task.Run(() => _trasAncillaryRepo.GetTrasDespatchHistoryById(dispatchDateId, dispatchTimeBlock, 0, true));

                        //check dispatch in process
                        int dispatchRunningStatus = await Task.Run(() => _trasAncillaryRepo.CheckTrasDispatchRunningStatus(dispatchDateId, dispatchTimeBlock, dispatchRequirement == null? 1 : dispatchRequirement.TrasTypeId, true));
                        if (dispatchRunningStatus == 0 || dispatchRunningStatus == 1)
                        {
                            TRASDespatchExceptionActivityModel ancillaryException = new TRASDespatchExceptionActivityModel()
                            {
                                ExecTime = DateFunctionalities.GetPrintLogTime(),
                                TimeBlockId = dispatchTimeBlock,
                                TRASTypeId = dispatchRequirement.TrasTypeId,
                                DateID = dispatchDateId,
                                ExceptionType = $"ScheduledJob process {_methodName} failed",
                                ExceptionMessage = _methodName + " - Auto Dispatch process failed - " + "Dispatch process in progress",
                                ExceptionCategoryID = (int)DispatchExceptionCategory.Dispatch
                            };
                            await _ancillaryActivityLogSvc.SaveTRASDespatchExecptionActivityLog(ancillaryException);
                            throw new Exception(" Dispatch process in progress ");
                        }
                        else if (dispatchRunningStatus == 2 || dispatchRunningStatus == 9)
                        {
                            TRASDespatchExceptionActivityModel ancillaryException = new TRASDespatchExceptionActivityModel()
                            {
                                ExecTime = DateFunctionalities.GetPrintLogTime(),
                                TimeBlockId = dispatchTimeBlock,
                                TRASTypeId = dispatchRequirement.TrasTypeId,
                                DateID = dispatchDateId,
                                ExceptionType = $"ScheduledJob process {_methodName} failed",
                                ExceptionMessage = _methodName + " - Auto Dispatch process failed - " + "Dispatch already processed",
                                ExceptionCategoryID = (int)DispatchExceptionCategory.Dispatch
                            };
                            await _ancillaryActivityLogSvc.SaveTRASDespatchExecptionActivityLog(ancillaryException);
                            throw new Exception(" Dispatch already processed ");

                        }// added status 9 for aborted status 

                        if (dispatchRequirement == null || dispatchRequirement.Id == 0 || dispatchRequirement.RequiredVolumeMW == 0)
                        {

                            //INSERT tras dispatch push status as aborted
                            trasDispatchData = new TRASDispatchDashboardActivityModel() 
                            {
                                TrasDispatchStatus = 9,
                                DateId = dispatchDateId,
                                TimeBlockId = dispatchTimeBlock,
                                DispatchStartTime = DateFunctionalities.GetPrintLogTime(),
                                ProcessID = reqId,
                                TrasTypeID = (int)RRASType.Up,
                                CreatedBy = "SYSTEM_ADMIN",
                                IsAbortedWithError = 0
                            };

                            TRASDespatchExceptionActivityModel ancillaryException = new TRASDespatchExceptionActivityModel()
                            {
                                ExecTime = DateFunctionalities.GetPrintLogTime(),
                                TimeBlockId = trasDispatchData.TimeBlockId,
                                TRASTypeId = trasDispatchData.TrasTypeID,
                                DateID = trasDispatchData.DateId,
                                ExceptionType = $"ScheduledJob process {_methodName} failed",
                                ExceptionMessage = _methodName + " - Auto Dispatch process failed - " + "Process completed no despatch",
                                ExceptionCategoryID = (int)DispatchExceptionCategory.Dispatch
                            };
                            await _ancillaryActivityLogSvc.SaveTRASDespatchExecptionActivityLog(ancillaryException);

                        }
                        else
                        {
                            //INSERT tras dispatch push status as new run
                            trasDispatchData = new TRASDispatchDashboardActivityModel()
                            {
                                TrasDispatchStatus = 0,
                                DateId = dispatchDateId,
                                TimeBlockId = dispatchTimeBlock,
                                DispatchStartTime = DateFunctionalities.GetPrintLogTime(),
                                ProcessID = reqId,
                                TrasTypeID = dispatchRequirement.TrasTypeId,
                                CreatedBy = "SYSTEM_ADMIN"
                            };
                        }                                         

                        await Task.Run(() => _trasAncillaryRepo.UpsertTrasDispatchDashboardActivity(trasDispatchData));
                        //trigger dispatch
                        _logger.LogInformation(_methodName + " Writing dispatch request in Kafka started");

                        //write request to kafka


                        TRASDespatchKafkaRequestModel dispatchKafkaRequest = new TRASDespatchKafkaRequestModel()
                        {
                            CreatedByUserName = "SYSTEM_ADMIN",
                            ReqId = reqId,
                            ProcessID = reqId,
                            DespatchForDate = DateFunctionalities.getDateInStringFormat(dispatchDateId),
                            TrasTypeId = (dispatchRequirement == null || dispatchRequirement.Id == 0) ? 1 : dispatchRequirement.TrasTypeId,
                            TimeBlockId = dispatchTimeBlock,
                            RequiredVolumeMW = (dispatchRequirement == null || dispatchRequirement.Id == 0) ? 0 : dispatchRequirement.RequiredVolumeMW,
                            ReasonTypeId = (dispatchRequirement == null || dispatchRequirement.Id == 0) ? 0 : dispatchRequirement.ReasonTypeId
                        };

                        //call producer
                        bool produced = await Task.Run(() => _dispatchProcessKafkaProducer.WriteMessage(dispatchKafkaRequest, UtilConstants.TOPIC_TRAS_COMBINED_DISPATCH_REQUEST));
                        if (produced)
                        {
                            _logger.LogInformation(_methodName + " Writing dispatch request in Kafka completed");
                            KafkaRequestModel kafkaData = KafkaUtil<TRASDespatchKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.ExternalServices,
                                (int)KafkaRequestStatus.Initiated, UtilConstants.TOPIC_TRAS_COMBINED_DISPATCH_REQUEST, Guid.Parse(dispatchKafkaRequest.ReqId), dispatchKafkaRequest.CreatedBy, dispatchKafkaRequest.ReqId,
                                dispatchKafkaRequest, false);
                            await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));
                        }

                    }                    
                }
                catch (Exception ex)
                {
                    _logger.LogError("Error in " + _methodName + " :: " + ex.StackTrace + " :: " + ex.Message);
                    //save into tras despatch exception table
                }
            }
            _logger.LogInformation(UtilConstants.METHOD_EXIT + _methodName);
        }
    }
}
