using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NOAR.INFRA.Models.DataModels;
using NOAR.INFRA.Models.ViewModels.NOCViewModels;

namespace AncillaryScheduledJobs2.Services
{
    public interface ITRASEmailServices
    {       
        void SendNLDCUserTrasRequirementReminderMailForDAM(List<User> userList, int currentDatePlusOneId);
        void SendNLDCUserTrasRequirementReminderMailForRTM(List<User> userList, int dateId, int timeblockId);       
    }
}
