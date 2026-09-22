using Microsoft.Extensions.Logging;
using NOAR.INFRA.Enums;
using NOAR.INFRA.Models.ViewModels;
using NOAR.INFRA.Service;
using NOAR.INFRA.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NOAR.INFRA.Models.DataModels;
using System.Text;
using NOAR.INFRA.Models.ViewModels.NOCViewModels;
using AncillaryScheduledJobs2.Repos;
using NOAR.INFRA.Repo;


namespace AncillaryScheduledJobs2.Services.Impl
{
    public class TRASEmailServices : ITRASEmailServices
    {
        private readonly ILogger<TRASEmailServices> _logger;
        internal string _methodName;
        private readonly IKafkaProducer<NotificationRequest> _notificationProducer;
        private IKafkaProducer<SendEmailObject> _producer;
        private readonly IDataFetcherRepo _dataFetcherRepo;
        private IUserRepo _userRepo;

        public TRASEmailServices(ILogger<TRASEmailServices> logger, IKafkaProducer<SendEmailObject> producer, IKafkaProducer<NotificationRequest> notificationProducer, IDataFetcherRepo dataFetcherRepo, IUserRepo userRepo)
        {
            _logger = logger;
            _producer = producer;
            _notificationProducer = notificationProducer;
            _dataFetcherRepo = dataFetcherRepo;
            _userRepo = userRepo;
        }      

        public async void SendNLDCUserTrasRequirementReminderMailForDAM(List<User> userList, int dateId)
        {
            _methodName = "SendNLDCUserTrasRequirementReminderMailForDAM";
            _logger.LogDebug(UtilConstants.METHOD_ENTRY + _methodName);

            try
            {
                List<string> emailList = new List<string>();
                List<string> emailcc = new List<string>();
                foreach (var user in userList)
                {
                    emailList.Add(user.Email);
                }
                string date = DateFunctionalities.getDateInStringFormat(dateId);
                SendEmailObject mailObject = new SendEmailObject()
                {
                    Recipients = emailList,
                    CCRecipients = emailcc,
                    TemplateId = (int)EmailEnums.TRASRequirementDAM,
                    IsMailEnabled = emailList.Count() == 0 ? false : true,
                    BodyObject = new { Date = date },
                    SubjectObject = new { Date = date },
                    Tag = UtilConstants.TRAS_REQUIREMENT_DAM,
                    EmailForApp = (int)EmailForApplicationTypeEnums.TRAS

                };
                await _producer.WriteMessage(mailObject, UtilConstants.TOPIC_EMAIL_OPS);
                _logger.LogDebug(UtilConstants.METHOD_EXIT + _methodName);
            }
            catch (Exception e)
            {
                _logger.LogError(e.StackTrace);
            }
        }

        public async void SendNLDCUserTrasRequirementReminderMailForRTM(List<User> userList, int dateId, int timeblockId)
        {
            _methodName = "SendNLDCUserTrasRequirementReminderMailForRTM";
            _logger.LogDebug(UtilConstants.METHOD_ENTRY + _methodName);

            try
            {
                List<string> emailList = new List<string>();
                List<string> emailcc = new List<string>();
                foreach (var user in userList)
                {
                    emailList.Add(user.Email);
                }
                string date = DateFunctionalities.getDateInStringFormat(dateId);

                SendEmailObject mailObject = new SendEmailObject()
                {
                    Recipients = emailList,
                    CCRecipients = emailcc,
                    TemplateId = (int)EmailEnums.TRASRequirementRTM,
                    IsMailEnabled = emailList.Count() == 0 ? false : true,
                    BodyObject = new { Date = date, SessionNo = timeblockId },
                    SubjectObject = new { Date = date, SessionNo = timeblockId },
                    Tag = UtilConstants.TRAS_REQUIREMENT_RTM,
                    EmailForApp = (int)EmailForApplicationTypeEnums.TRAS

                };
                await _producer.WriteMessage(mailObject, UtilConstants.TOPIC_EMAIL_OPS);
                _logger.LogDebug(UtilConstants.METHOD_EXIT + _methodName);
            }
            catch (Exception e)
            {
                _logger.LogError(e.StackTrace);
            }
        }       
    }
}
