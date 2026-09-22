using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AncillaryScheduledJobs2.Repos
{
    public interface ITRASDataMoverRepo
    {
        void MoveTRASDataToCassandra(Dictionary<string, string> dataList);
        List<string> GetTRASRldcGeneratorScheduleIds(int id, int fromDate, int toDate);
        void DeleteTRASRldcGeneratorScheduleData(int type, List<string> ids);
        void DeleteTRASGEnSpinningReserveData(int fromDate, int toDate);
    }
}
