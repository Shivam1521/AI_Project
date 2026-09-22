using NOAR.INFRA.Models.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AncillaryScheduledJobs.Services
{
    public interface ITRASRequirementService
    {
        Task<List<TrasRequirementDataViewModel>> GetTrasRequirementData(int dateId, int marketType, int timeblockId);
        Task<int> GetRTMMasterIDForTRAS(int startBlock = 0);
    }
}
