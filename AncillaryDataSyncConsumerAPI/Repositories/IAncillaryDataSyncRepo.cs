using NOAR.INFRA.Models.DataModels;
using NOAR.INFRA.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AncillaryDataSyncConsumerAPI.Repositories
{
    public interface IAncillaryDataSyncRepo
    {
        int SaveAncillaryShortfallMasterForDataSync(AncillaryShortfallModels ancillaryShortfallMasteData, int regionId, int isActive);
        void DeleteAncillaryShortfallForDataSync(int regionId, string currDate);
        void SaveAncillaryShortfallForDataSync(List<Sellerwisedetailslist> sellerWiseDetailsList, int trasRLDCGeneratorMasterId);
        void SaveCentralizedGeneratorScheduleDataSync(List<Sellerwisedetailslist> sellerWiseDetailsList, Dictionary<int, int> parentDataList, List<TRASwbesNoarMappingModel> mappingDataList);
    }
}
