using NOAR.INFRA.Models.DataModels;
using NOAR.INFRA.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AncillaryScheduledJobs2.Repos
{
    public interface ITRASDataFetcherRepo
    {
        List<TRASCassandraBidDataModel> FetchTRASPriceVolumeCurveRTMData(int dateID);
        List<TRASCassandraBidDataModel> FetchTRASPriceVolumeCurveDAMData(int dateID);
        List<TRASCassandraRequirementDataModel> FetchTrasRequirement(int dateID);
        string GetTRASPushTimeFromConfig();
        List<TRASMarketSnapshotCassandraDataModel> FetchTRASMarketSnapshotReportData(int dateInt);
    }
}
