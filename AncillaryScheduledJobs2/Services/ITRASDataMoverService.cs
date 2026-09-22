using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AncillaryScheduledJobs2.Services
{
    public interface ITRASDataMoverService
    {
        Task MoveTRASApplicationData();
        Task TRASGeneratorScheduleDataRemoveService();
    }
}
