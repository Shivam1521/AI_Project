using Microsoft.Extensions.Logging;
using NOAR.INFRA.Models.DataModels;
using NOAR.INFRA.Models.ViewModels;
using NOAR.INFRA.Service;
using NOAR.INFRA.Utilities;
using AncillaryScheduledJobs2.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AncillaryScheduledJobs2.Services.Impl
{
    public class TRASRequirementService : ITRASRequirementService
    {
        private readonly ILogger<TRASRequirementService> _logger;
        private readonly ITRASRequirementRepo _trasRequirementRepo;
        private ITimeblockService _timeblockService;
        internal string _methodName;
        public TRASRequirementService(ILogger<TRASRequirementService> logger, ITRASRequirementRepo trasRequirementRepo, ITimeblockService timeblockService)
        {
            _logger = logger;
            _trasRequirementRepo = trasRequirementRepo;
            _timeblockService = timeblockService;
        }

        public async Task<List<TrasRequirementDataViewModel>> GetTrasRequirementData(int dateId, int marketType, int timeblockId)
        {
            _methodName = "GetTrasRequirementData";
            List<TrasRequirementDataViewModel> dataList = new List<TrasRequirementDataViewModel>();
            _logger.LogDebug(UtilConstants.METHOD_ENTRY + "::" + _methodName);
            try
            {
                dataList = await Task.Run(() => _trasRequirementRepo.GetTrasRequirementData(dateId, marketType, timeblockId));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message + "::" + e.StackTrace);
            }

            _logger.LogDebug(UtilConstants.METHOD_EXIT + "::" + _methodName);
            return dataList;
        }

        public async Task<int> GetRTMMasterIDForTRAS(int startBlock = 0)
        {
            int rtmMasterID = 0;
            try
            {
                DateTime istTime = DateTime.UtcNow.AddMinutes(UtilConstants.UTC_IST_TIME_GAP_MINUTE);
                TimeSpan interval = istTime.Subtract(istTime.Date);
                List<TRASRTMTimeSlotViewModel> timeSlots = await Task.Run(() => _timeblockService.getRTMTimeSlotsForTRAS());
                int time = interval.Minutes > 9 ? Convert.ToInt32(interval.Hours.ToString() + interval.Minutes.ToString()) :
                                              Convert.ToInt32(interval.Hours.ToString() + "0" + interval.Minutes.ToString());
                TRASRTMTimeSlotViewModel applicableSlot = timeSlots.Find(x => x.StartTime <= time && x.EndTime >= time);
                if (startBlock != 0)
                {
                    var applicableTimeBlockSlot = timeSlots.Find(x => x.SlotStartTimeBlock == startBlock || x.SlotEndTimeBlock == startBlock);
                    if (applicableTimeBlockSlot != null)
                    {
                        rtmMasterID = applicableTimeBlockSlot.RtmMasterID;
                    }
                }
                else
                {
                    if (applicableSlot != null)
                    {
                        rtmMasterID = applicableSlot.RtmMasterID;
                    }
                    else
                    {
                        applicableSlot = timeSlots.Find(x => x.StartTime <= time && x.StartTime + 29 >= time);
                        rtmMasterID = applicableSlot.RtmMasterID;
                    }
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                throw ex;
            }
            return rtmMasterID;
        }

    }
}
