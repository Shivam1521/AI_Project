using Devart.Data.Oracle;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NOAR.INFRA.Models.DataModels;
using NOAR.INFRA.Utilities;
using AncillaryScheduledJobs2.Repos.BaseRepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AncillaryScheduledJobs2.Repos.Implementations
{
    public class TRASRequirementRepo : ScheduledJobRepo, ITRASRequirementRepo
    {
        internal string _methodName;
        public TRASRequirementRepo(IConfiguration config, ILogger<TRASRequirementRepo> logger) : base(config, logger)
        {

        }
        public List<TrasRequirementDataViewModel> GetTrasRequirementData(int dateId, int marketType, int timeblockId)
        {
            _methodName = "GetTrasRequirementData";
            _logger.LogDebug(UtilConstants.METHOD_ENTRY + _methodName);
            List<TrasRequirementDataViewModel> trasDetailsList = new List<TrasRequirementDataViewModel>();
            try
            {
                using (OracleConnection connection = new OracleConnection(connectionStr))
                {
                    connection.Direct = true;
                    connection.Open();

                    using (OracleCommand command = connection.CreateCommand())
                    {
                        command.CommandText = UtilConstants.QUERY_GET_TRAS_UPLOADED_DATA;
                        command.Parameters.Add(UtilConstants.FIELD_PROCESS_TYPE, marketType);
                        command.Parameters.Add(UtilConstants.FIELD_DATE_ID, dateId);
                        if (timeblockId != 0)
                        {
                            command.CommandText += " AND TIMEBLOCKID =:" + UtilConstants.FIELD_TIMEBLOCKID;
                            command.Parameters.Add(UtilConstants.FIELD_TIMEBLOCKID, timeblockId);
                        }
                        using (OracleDataReader dataReader = command.ExecuteReader())
                        {
                            int idIdx = dataReader.GetOrdinal("ID");
                            int dateIdx = dataReader.GetOrdinal("DATE_ID");
                            int timeBlockIdx = dataReader.GetOrdinal("TIMEBLOCKID");
                            int allIndiaIdx = dataReader.GetOrdinal("All_India");
                            int createdOnIndex = dataReader.GetOrdinal("CREATED_ON");
                            int createdByIndex = dataReader.GetOrdinal("CREATED_BY");
                            int commentIndex = dataReader.GetOrdinal("COMMENTS");
                            while (dataReader.Read())
                            {
                                TrasRequirementDataViewModel trasReqTempDataObj = new TrasRequirementDataViewModel();
                                trasReqTempDataObj.Id = dataReader.GetInt32(idIdx);
                                trasReqTempDataObj.Date = DateFunctionalities.getDateInStringFormat(dataReader.GetInt32(dateIdx));
                                trasReqTempDataObj.TimeBlockId = dataReader.GetInt32(timeBlockIdx);
                                trasReqTempDataObj.All_India = dataReader.GetDecimal(allIndiaIdx);
                                trasReqTempDataObj.CreatedOn = dataReader.GetDateTime(createdOnIndex);
                                trasReqTempDataObj.CreatedBy = dataReader.GetString(createdByIndex);
                                trasReqTempDataObj.Comments = dataReader.GetString(commentIndex);
                                trasDetailsList.Add(trasReqTempDataObj);
                            }
                        }
                    }
                }
                _logger.LogDebug(UtilConstants.METHOD_EXIT + _methodName);
            }
            catch (Exception e)
            {
                _logger.LogError(_methodName + ":: " + e.StackTrace);
                throw;
            }
            return trasDetailsList;
        }

    }
}
