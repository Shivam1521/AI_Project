using NOAR.INFRA.Models.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AncillaryScheduledJobs2.Repos
{
    public interface ITRASRequirementRepo
    {
        List<TrasRequirementDataViewModel> GetTrasRequirementData(int dateId, int marketType, int timeblockId);
    }
}
