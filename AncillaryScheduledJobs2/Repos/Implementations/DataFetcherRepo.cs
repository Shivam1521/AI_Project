using Devart.Data.Oracle;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NOAR.INFRA.Models.DataModels;
using NOAR.INFRA.Utilities;
using AncillaryScheduledJobs2.Repos.BaseRepo;
using AncillaryScheduledJobs2.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AncillaryScheduledJobs2.Repos.Implementations
{
    public class DataFetcherRepo : ScheduledJobRepo, IDataFetcherRepo
    {
        public DataFetcherRepo(IConfiguration config, ILogger<DataFetcherRepo> logger) : base(config, logger)
        {

        }
        public List<TransformedApplicationData> fetchTransformedAppData()
        {
            _methodName = "fetchTransformedAppData";
            _logger.LogDebug(UtilConstants.METHOD_ENTRY + _methodName);
            List<TransformedApplicationData> list = new List<TransformedApplicationData>();
            try
            {
                using (OracleConnection connection = new OracleConnection(connectionStr))
                {
                    connection.Direct = true;
                    connection.Open();
                    using (OracleCommand command = connection.CreateCommand())
                    {
                        command.CommandText = Constants.QUERY_GET_TRANSFORMED_APP_DATA;

                        using (OracleDataReader dataReader = command.ExecuteReader())
                        {
                            int idIndex = dataReader.GetOrdinal("ID");
                            int applicantIndex = dataReader.GetOrdinal("APPLICANT_ID");
                            int approvedReqIndex = dataReader.GetOrdinal("application_approved_reqs");
                            int chargesIndex = dataReader.GetOrdinal("application_charges");
                            int appNoIndex = dataReader.GetOrdinal("application_no");
                            int appTypeIndex = dataReader.GetOrdinal("application_type");
                            int approvalNoIndex = dataReader.GetOrdinal("approval_no");
                            int buyerIdIndex = dataReader.GetOrdinal("buyer_id");
                            int buyernameIndex = dataReader.GetOrdinal("buyer_name");
                            int buyerRegionIdIndex = dataReader.GetOrdinal("buyer_region_id");
                            int buyerRegNameIndex = dataReader.GetOrdinal("buyer_region_name");
                            int buyerStateIndex = dataReader.GetOrdinal("buyer_state");
                            int buyerStateIdIndex = dataReader.GetOrdinal("buyer_state_id");
                            int applicantNameIndex = dataReader.GetOrdinal("name_of_applicant");
                            int revisionNoIndex = dataReader.GetOrdinal("revision_no");
                            int sellerIdIndex = dataReader.GetOrdinal("seller_id");
                            int sellerNameIndex = dataReader.GetOrdinal("seller_name");
                            int sellerRegIdIndex = dataReader.GetOrdinal("seller_region_id");
                            int sellerRegNameIndex = dataReader.GetOrdinal("seller_region_name");
                            int sellerStateIndex = dataReader.GetOrdinal("seller_state");
                            int sellerStateIdIndex = dataReader.GetOrdinal("seller_state_id");
                            int statusIndex = dataReader.GetOrdinal("status");
                            int monthYrIndex = dataReader.GetOrdinal("Month_year");
                            int appFromIndex = dataReader.GetOrdinal("app_from_date");
                            int appToIndex = dataReader.GetOrdinal("app_to_date");
                            while (dataReader.Read())
                            {
                                TransformedApplicationData data = new TransformedApplicationData
                                {
                                    ApplicantId = dataReader.GetString(applicantIndex),
                                    ApplicantName = dataReader.GetString(applicantNameIndex),
                                    ApplicationApprovedReq = dataReader.GetString(approvedReqIndex),
                                    ApplicationCharges = dataReader.GetString(chargesIndex),
                                    ApplicationNo = dataReader.GetString(appNoIndex),
                                    ApplicationType = dataReader.GetString(appTypeIndex),
                                    ApprovalNo = dataReader.GetString(approvalNoIndex),
                                    BuyerId = dataReader.GetString(buyerIdIndex),
                                    BuyerName = dataReader.GetString(buyernameIndex),
                                    BuyerRegionId = dataReader.GetInt32(buyerRegionIdIndex),
                                    BuyerRegionName = dataReader.GetString(buyerRegNameIndex),
                                    BuyerStateId = dataReader.GetInt32(buyerStateIdIndex),
                                    BuyerStateName = dataReader.GetString(buyerStateIndex),
                                    Id = dataReader.GetInt32(idIndex),
                                    Revision = dataReader.GetInt32(revisionNoIndex),
                                    SellerId = dataReader.GetString(sellerIdIndex),
                                    SellerName = dataReader.GetString(sellerNameIndex),
                                    SellerRegionId = dataReader.GetInt32(sellerRegIdIndex),
                                    SellerRegionName = dataReader.GetString(sellerRegNameIndex),
                                    SellerState = dataReader.GetString(sellerStateIndex),
                                    SellerStateId = dataReader.GetInt32(sellerStateIdIndex),
                                    Status = dataReader.GetInt32(statusIndex),
                                    MonthYear = dataReader.GetString(monthYrIndex),
                                    AppFromDate = dataReader.GetInt32(appFromIndex),
                                    AppToDate = dataReader.GetInt32(appToIndex)
                                };
                                list.Add(data);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                _logger.LogError(_methodName + ":: " + e.StackTrace);
                throw e;
            }
            _logger.LogDebug(UtilConstants.METHOD_EXIT + _methodName);
            return list;
        }
        public List<APISecretExpiryNotification> GetAllEmailstoNotify()
        {
            _methodName = "GetAllEmailstoNotify";
            _logger.LogDebug(UtilConstants.METHOD_ENTRY + _methodName);
            List<APISecretExpiryNotification> list = new List<APISecretExpiryNotification>();
            try
            {
                using (OracleConnection connection = new OracleConnection(connectionStr))
                {
                    connection.Direct = true;
                    connection.Open();
                    using (OracleCommand command = connection.CreateCommand())
                    {
                        command.CommandText = Constants.QUERY_GET_EMAILS_OF_ABOUT_TO_EXP_KEY;

                        using (OracleDataReader dataReader = command.ExecuteReader())
                        {
                            int emailIndex = dataReader.GetOrdinal("email");
                            int daysRemainingIndex = dataReader.GetOrdinal("Days_Remains");
                            int ApiKeyNameIndex = dataReader.GetOrdinal("api_key_name");
                            int TokenForUserIndex = dataReader.GetOrdinal("token_for_user");
                            int RoleNameIndex = dataReader.GetOrdinal("role_name");
                            int roleIdIndex = dataReader.GetOrdinal("role_id");
                            int entityIdIndex = dataReader.GetOrdinal("entity_id");

                            while (dataReader.Read())
                            {
                                APISecretExpiryNotification data = new APISecretExpiryNotification
                                {
                                    Email = dataReader.GetString(emailIndex),
                                    DaysRemaining = dataReader.GetInt32(daysRemainingIndex),
                                    ApiKeyName = dataReader.GetString(ApiKeyNameIndex),
                                    TokenForUser = dataReader.GetString(TokenForUserIndex),
                                    RoleName = dataReader.GetString(RoleNameIndex),
                                    RoleId = dataReader.GetInt32(roleIdIndex),
                                    EntityId = dataReader.GetString(entityIdIndex)
                                };
                                list.Add(data);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                _logger.LogError(_methodName + ":: " + e.StackTrace);
                throw e;
            }
            _logger.LogDebug(UtilConstants.METHOD_EXIT + _methodName);
            return list;
        }
    }
}
