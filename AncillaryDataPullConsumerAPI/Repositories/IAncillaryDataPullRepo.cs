using NOAR.INFRA.Models.DataModels;
using NOAR.INFRA.Models.DataModels.Ancillary;
using NOAR.INFRA.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AncillaryDataPullConsumerAPI.Repositories
{
    public interface IAncillaryDataPullRepo
    {
        void SaveAncillaryShortfallData(List<Sellerwisedetailslist> sellerWiseDetailsList, int trasRLDCGeneratorMasterId);
        int SaveAncillaryShortfallMasterData(AncillaryShortfallModels ancillaryShortfallMasteData, int regionId, int isActive, int revNo);
        void SaveAncillaryShortfallArchiveData(List<AncillaryShortfallArchiveModel> ancillaryShortfallArchiveModelList);
        void UpdateAncillaryShortfallArchiveData(int regionId , string curDate);
        void DeleteAncillaryShortfallData(int regionId , string currDate);
        void SaveGeneratorFlagPullData(List<AncillaryShortfallGeneratorFlagPullDataModels> flagPullDataList);
        void UpdateGeneratorFlagPullDataIsActive(List<AncillaryShortfallGeneratorFlagPullDataModels> flagPullDataList);
        void UpdateGeneratorDespenseFlagFromPullData(int dateID, int fromTimeblockID, int toTimeblockID);

        void SaveCentralizedGeneratorScheduleData(List<Sellerwisedetailslist> sellerWiseDetailsList, Dictionary<int, int> parentDataList, List<TRASwbesNoarMappingModel> mappingDataList);
        int SaveGeneratorScheduleMasterData(TrasWbesGenScheduleModel generatorScheduleMasterData, int regionId, int isActive);
        void SaveEmergencyGeneratorScheduleData(List<EmergencyGeneratorScheduleRepoModel> sellerWiseDetailsList, Dictionary<int, int> parentDataList, List<TRASwbesNoarMappingModel> mappingDataList);
        void DeleteIntraStateData(string currDate);
        int SaveIntraStateMasterData(TRASIntraStateGeneratorPullModel generatorScheduleMasterData, int revNo, int dateId);
        void SaveIntraStateDetailData(List<EmergencyGeneratorScheduleRepoModel> sellerWiseDetailsList, Dictionary<int, int> parentDataList);
        void DelsertGeneratorScheduleDataForSpinningReserve(int dateId, int timeBlockId);

    }
}
