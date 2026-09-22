using NOAR.INFRA.Models.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AncillaryScheduledJobs2.Repos
{
    public interface IDataFetcherRepo
    {
        List<TransformedApplicationData> fetchTransformedAppData();
        List<APISecretExpiryNotification> GetAllEmailstoNotify();
    }
}
