using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NOAR.INFRA.Enums;
using NOAR.INFRA.Exceptions;
using NOAR.INFRA.Models.DataModels;
using NOAR.INFRA.Models.ViewModels;
using NOAR.INFRA.Repo;
using NOAR.INFRA.Repositories;
using NOAR.INFRA.Service;
using NOAR.INFRA.Services;
using NOAR.INFRA.Utilities;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AncillaryScheduledJobs2.Jobs
{
    [DisallowConcurrentExecution]
    public class RTMClearingCheckJob : IJob
    {
        private readonly ILogger<RTMClearingCheckJob> _logger;
        public IServiceProvider _services { get; }
        //private ITRASAncillaryService _trasAncillaryService;

        public RTMClearingCheckJob(ILogger<RTMClearingCheckJob> logger, IServiceProvider services)
        {
            _logger = logger;
            _services = services;
            //_trasAncillaryService = trasAncillaryService;
        }
        public async Task Execute(IJobExecutionContext context)
        {
            _logger.LogInformation($"{UtilConstants.METHOD_ENTRY}:: RTMClearingCheckJob");
            using (var scope = _services.CreateScope())
            {
                var _kafkaRequestRepo = scope.ServiceProvider
                        .GetRequiredService<IKafkaRequestRepo>();
                var _clearingCheckProducer = scope.ServiceProvider
                    .GetRequiredService<IKafkaProducer<ClearingReqModel>>();
                var _timeblockService = scope.ServiceProvider
                    .GetRequiredService<ITimeblockService>();
                var _userRepo = scope.ServiceProvider
                    .GetRequiredService<IUserRepo>();
                var _activityLog = scope.ServiceProvider
                    .GetRequiredService<ICollectiveActivityLog>();
                var _ancillaryActivityLogRepo = scope.ServiceProvider
                    .GetRequiredService<IAncillaryActivityLogRepo>();
                var _ancillaryActivityLog = scope.ServiceProvider
                    .GetRequiredService<IAncillaryActivityLogService>();
                var _trasAncillaryRepo = scope.ServiceProvider
                    .GetRequiredService<ITRASAncillaryRepo>();

                User user = await Task.Run(() => _userRepo.GetSystemUser());
                string userid = string.Empty;
                string userName = string.Empty;

                try
                {
                    DateTime currentTime = DateTime.UtcNow.AddMinutes(UtilConstants.UTC_IST_TIME_GAP_MINUTE);
                    List<TRASRTMTimeSlotViewModel> timeSlots = await Task.Run(() => _timeblockService.getRTMTimeSlotsForTRAS());
                    TimeSpan interval = currentTime.Subtract(currentTime.Date);
                    int intervalTime = interval.Hours * 100 + interval.Minutes;
                    TRASRTMTimeSlotViewModel applicableSlot = timeSlots.Find(x => intervalTime >= x.ClearingStartTime && intervalTime <= x.ClearingEndTime);
                    if (applicableSlot == null)
                    {
                        throw new ValidationException("SaveRTMClearingCheck not in valid timeslot");
                    }
                    currentTime = currentTime.AddHours(1);

                    userid = user != null ? user.UserId : "";
                    userName = user != null ? user.Username : "";
                    int RtmMasterId = applicableSlot.RtmMasterID;
                    int processDate = DateFunctionalities.getDateInNumberFormat(currentTime.Date);

                    // Generating & Moving Raw Bid Data to Required format
                    //await Task.Run(() => _trasAncillaryService.MoveRTMBidDataForProcessing(processDate, userid));
                    //End


                    bool TRASReqUp;
                    bool TRASReqDn;
                    bool fileStatusUp;
                    bool fileStatusDn;


                    string upMsg = string.Empty;
                    string dnMsg = string.Empty;

                    int upClearingStatus = await Task.Run(() => _trasAncillaryRepo.GetRTMBidFinalClearingStatus(processDate, (int)RRASType.Up, applicableSlot.RtmMasterID));
                    int downClearingStatus = await Task.Run(() => _trasAncillaryRepo.GetRTMBidFinalClearingStatus(processDate, (int)RRASType.Down, applicableSlot.RtmMasterID));


                    List<TRASStatusCheckModel> status = await Task.Run(() => _trasAncillaryRepo.GetTrasFileAndReqStatusRtm(processDate, applicableSlot.SlotStartTimeBlock,
                        applicableSlot.SlotEndTimeBlock));
                    int statusUp = -1;
                    int statusdn = -1;

                    statusUp = status.Find(v => v.TrasType == 1 && v.Priority == 3).Status;
                    statusdn = status.Find(v => v.TrasType == 2 && v.Priority == 3).Status;

                    if (statusUp == 1 || statusdn == 1)
                    {
                        if (statusUp != 1)
                        {
                            upMsg = "Up process restricted";
                        }
                        if (statusdn != 1)
                        {
                            dnMsg = "Down process restricted";
                        }
                    }
                    else
                    {
                        TRASReqUp = status.Find(v => v.TrasType == 1 && v.Priority == 2).Status == 1 ? true : false;
                        TRASReqDn = status.Find(v => v.TrasType == 2 && v.Priority == 2).Status == 1 ? true : false;
                        fileStatusUp = status.Find(v => v.TrasType == 1 && v.Priority == 1).Status == 1 ? true : false;
                        fileStatusDn = status.Find(v => v.TrasType == 2 && v.Priority == 1).Status == 1 ? true : false;
                        if (fileStatusUp || fileStatusDn)
                        {
                            if (fileStatusUp && !TRASReqUp)
                            {
                                upMsg = "Up requirement not found";
                                if (!fileStatusDn)
                                {
                                    throw new NOAR.INFRA.Exceptions.ValidationException(upMsg);
                                }
                            }
                            else if (fileStatusUp && !TRASReqDn)
                            {
                                dnMsg = "Down requirement not found";
                                if (!fileStatusUp)
                                {
                                    throw new NOAR.INFRA.Exceptions.ValidationException(dnMsg);
                                }
                            }
                            if (!TRASReqUp && !TRASReqDn)
                            {
                                throw new NOAR.INFRA.Exceptions.ValidationException("Requirement data not pushed");
                            }
                            if (TRASReqUp || TRASReqDn)
                            {
                                if (statusUp != 1 || statusdn != 1)
                                {
                                    throw new NOAR.INFRA.Exceptions.ValidationException("Valid requirement/bid data match not found for any timeblock");
                                }

                            }
                        }
                        else
                        {
                            if (!TRASReqUp && !TRASReqDn)
                            {
                                throw new NOAR.INFRA.Exceptions.ValidationException("Requirement and Bid data not pushed");
                            }
                            throw new NOAR.INFRA.Exceptions.ValidationException("Bid data not pushed");
                        }
                    }
                    bool uptrigger = false;
                    bool dntrigger = false;


                    #region NLDC Activity log 
                    if (upMsg.Length == 0 && upClearingStatus == 0)
                    {
                        var NLDCLogUp = await Task.Run(() => _activityLog.UpdateRTMNLDCClearanceActivityLog(0, (int)TRASType.UP, processDate, RtmMasterId, userid));
                        uptrigger = true;
                        //kafka
                        string reqIdUp = Guid.NewGuid().ToString();
                        ClearingReqModel requestUp = new ClearingReqModel();
                        requestUp.TrasType = (int)TRASType.UP;   //for both up and down process will happend         
                        requestUp.CreatedBy = userid;
                        requestUp.CreatedByUserName = userName;
                        requestUp.ReqId = reqIdUp;
                        requestUp.ProcessdateInt = processDate;
                        requestUp.ISTTime = currentTime;
                        requestUp.RtmMasterId = RtmMasterId;
                        //call producer
                        bool producedUp = await Task.Run(() => _clearingCheckProducer.WriteMessage(requestUp, UtilConstants.TOPIC_SAVE_BID_CLEARING_DATA_UP_RTM));
                        if (producedUp)
                        {
                            KafkaRequestModel kafkaData = KafkaUtil<ClearingReqModel>.populateKafkaRequestModel((int)ModuleType.ExternalServices,
                                (int)KafkaRequestStatus.Initiated, UtilConstants.TOPIC_SAVE_BID_CLEARING_DATA_UP_RTM, Guid.Parse(requestUp.ReqId), requestUp.CreatedBy, requestUp.ReqId,
                                requestUp, false);
                            await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));
                        }
                    }
                    if (dnMsg.Length == 0 && downClearingStatus == 0)
                    {
                        var NLDCLogDown = await Task.Run(() => _activityLog.UpdateRTMNLDCClearanceActivityLog(0, (int)TRASType.DOWN, processDate, RtmMasterId, userid));
                        dntrigger = true;
                        //kafka
                        string reqId = Guid.NewGuid().ToString();
                        ClearingReqModel request = new ClearingReqModel();
                        request.TrasType = (int)TRASType.DOWN;   //for both up and down process will happend         
                        request.CreatedBy = userid;
                        request.CreatedByUserName = userName;
                        request.ReqId = reqId;
                        request.ProcessdateInt = processDate;
                        request.ISTTime = currentTime;
                        request.RtmMasterId = RtmMasterId;
                        //call producer
                        bool producedDn = await Task.Run(() => _clearingCheckProducer.WriteMessage(request, UtilConstants.TOPIC_SAVE_BID_CLEARING_DATA_DN_RTM));

                        if (producedDn)
                        {
                            KafkaRequestModel kafkaData = KafkaUtil<ClearingReqModel>.populateKafkaRequestModel((int)ModuleType.ExternalServices,
                                (int)KafkaRequestStatus.Initiated, UtilConstants.TOPIC_SAVE_BID_CLEARING_DATA_DN_RTM, Guid.Parse(request.ReqId), request.CreatedBy, request.ReqId,
                                request, false);
                            await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));
                        }
                    }
                    #endregion
                    if (uptrigger || dntrigger)
                    {
                        TRASWorkflowModel objTRASWorkflowModel = new TRASWorkflowModel();
                        objTRASWorkflowModel.DateId = processDate;
                        objTRASWorkflowModel.ProcessType = (int)CollectiveProcessType.RTM;
                        objTRASWorkflowModel.PXID = "";
                        objTRASWorkflowModel.FromBlock = applicableSlot.SlotStartTimeBlock;
                        objTRASWorkflowModel.ToBlock = applicableSlot.SlotEndTimeBlock;
                        objTRASWorkflowModel.ModifiedBy = userid;
                        string updownstatus = uptrigger && dntrigger ? "UP-DOWN" : uptrigger ? "UP" : dntrigger ? "DOWN" : "";
                        objTRASWorkflowModel.Action = $"{userName} started Clearing Check for RunNum {applicableSlot.RtmMasterID}  TRAS-Type - {updownstatus}";

                        await Task.Run(() => _ancillaryActivityLogRepo.SaveTRASActionWorkflowHistoryRTM(objTRASWorkflowModel));
                    }
                }
                catch (ValidationException ex)
                {
                    _logger.LogError(ex.StackTrace);
                    TRASRTMExceptionActivityModel ancillaryException = new TRASRTMExceptionActivityModel()
                    {
                        DateID = DateFunctionalities.getDateInNumberFormat(DateTime.Now),
                        RTMMasterID = await _ancillaryActivityLog.GetRTMMasterIDForTRAS(),
                        TRASType = 0,
                        ExceptionType = $" RTMClearingCheckJob - {UtilConstants.VALIDATION_EXCEPTION}",
                        ExceptionMessage = ex.Message,
                        CreatedBy = userid
                    };
                    await _ancillaryActivityLog.SaveTRASRTMExecptionActivityLog(ancillaryException);
                    //
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex.StackTrace);
                    TRASRTMExceptionActivityModel ancillaryException = new TRASRTMExceptionActivityModel()
                    {
                        DateID = DateFunctionalities.getDateInNumberFormat(DateTime.Now),
                        RTMMasterID = await _ancillaryActivityLog.GetRTMMasterIDForTRAS(),
                        TRASType = 0,
                        ExceptionType = $" RTMClearingCheckJob - {UtilConstants.VALIDATION_EXCEPTION}",
                        ExceptionMessage = ex.Message,
                        CreatedBy = userid
                    };
                    await _ancillaryActivityLog.SaveTRASRTMExecptionActivityLog(ancillaryException);
                    //
                }
            }
            _logger.LogInformation($"{UtilConstants.METHOD_EXIT}:: RTMClearanceCheckJob");
        }
    }
}
