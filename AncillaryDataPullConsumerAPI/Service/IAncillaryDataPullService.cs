using NOAR.INFRA.Models.DataModels;
using NOAR.INFRA.Models.ViewModels;
using System.Threading.Tasks;

namespace AncillaryDataPullConsumerAPI.Service
{
    public interface IAncillaryDataPullService
    {
        Task SaveAncillaryGeneratorShortfallData(TRASShortfallKafkaRequestModel ancillaryShortfallKafkaModel, string topicName);
        Task PullGeneratorsFlagData(TRASShortfallKafkaRequestModel ancillaryShortfallKafkaModel, string topicName);
        Task SaveTRASIntraStateData(TRASShortfallKafkaRequestModel ancillaryShortfallKafkaModel, string topicName);
        Task SaveAncillaryATCDataKafkaConsumerService(TRASShortfallKafkaRequestModel ancillaryShortfallKafkaModel, string topicName);
    }
}