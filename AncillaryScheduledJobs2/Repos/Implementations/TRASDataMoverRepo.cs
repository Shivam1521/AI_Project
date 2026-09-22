using Cassandra;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NOAR.INFRA.Models.DataModels;
using NOAR.INFRA.Utilities;
using AncillaryScheduledJobs2.Repos.BaseRepo;
using AncillaryScheduledJobs2.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using Devart.Data.Oracle;
using System.Text;

namespace AncillaryScheduledJobs2.Repos.Implementations
{
    public class TRASDataMoverRepo : CassandraBaseRepo, ITRASDataMoverRepo
    {
        protected readonly string connectionStr;
        public TRASDataMoverRepo(IConfiguration config, ILogger<TRASDataMoverRepo> logger) : base(config, logger)
        {
            connectionStr = _config.GetConnectionString("NOARDB");
        }
        public void MoveTRASDataToCassandra(Dictionary<string, string> dataList)
        {
            const string _methodName = "MoveTRASDataToCassandra";
            _logger.LogDebug(UtilConstants.METHOD_ENTRY + _methodName);
            try
            {
                using (ISession session = getSessionTest())
                {
                    PreparedStatement preparedStatement = session.Prepare(UtilConstants.QUERY_SAVE_TRAS_DATA_TO_CASSANDRA);
                    BatchStatement statement = null;
                    foreach (var item in dataList)
                    {
                        statement = new BatchStatement();
                        statement.Add(preparedStatement
                                .Bind(item.Value, DateTime.UtcNow, item.Key));
                        session.Execute(statement);
                        _logger.LogDebug("Date Moved for Key - " + item.Key.ToString());
                    }
                    _logger.LogDebug("TRAS Data Moved");
                }
            }
            catch (Exception e)
            {
                _logger.LogError(_methodName + "::" + e.StackTrace);
            }
            _logger.LogDebug(UtilConstants.METHOD_EXIT + _methodName);
        }

        public List<string> GetTRASRldcGeneratorScheduleIds(int typeId, int fromDate, int toDate)
        {
            string _methodName = "GetTRASRldcGeneratorScheduleIds";
            _logger.LogInformation(UtilConstants.METHOD_ENTRY + _methodName);
            List<string> iDList = new List<string>();
            try
            {
                using (OracleConnection connection = new OracleConnection(connectionStr))
                {
                    connection.Direct = true;
                    connection.Open();
                    using (OracleCommand command = connection.CreateCommand())
                    {
                        try
                        {
                            if(typeId == 1) //details 
                            {
                                command.CommandText = Constants.QUERY_GET_TRAS_RLDC_GENERATOR_SELLER_WISE_DETAIL_IDS;
                            }
                            else if(typeId == 2) //master
                            {
                                command.CommandText = Constants.QUERY_GET_TRAS_RLDC_GENERATOR_SHORTFALL_MASTER_IDS;
                            }
                            command.Parameters.Add(Constants.FIELD_FROM_DATE, fromDate);
                            command.Parameters.Add(Constants.FIELD_TO_DATE, toDate);
                            using (OracleDataReader dataReader = command.ExecuteReader())
                            {

                                int iDIndex = dataReader.GetOrdinal("ID");
                                while (dataReader.Read())
                                {
                                    string id = dataReader.GetString(iDIndex);
                                    iDList.Add(id);
                                }
                            }
                        }
                        catch (OracleException ex)
                        {
                            _logger.LogError(_methodName + ":: " + ex.StackTrace + ":: " + ex.Message);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                _logger.LogError(_methodName + ":: " + e.StackTrace + ":: " + e.Message);
            }
            _logger.LogInformation(UtilConstants.METHOD_EXIT + _methodName);
            return iDList;
        }

        public void DeleteTRASRldcGeneratorScheduleData(int type, List<string> ids)
        {
            string _methodName = "DeleteTRASRldcGeneratorScheduleData";
            _logger.LogInformation(UtilConstants.METHOD_ENTRY + _methodName);

            try
            {
                // Convert List<string> to List<int>
                List<int> intIds = ids.Select(int.Parse).ToList();

                int batchSize = UtilConstants.BATCH_SIZE_MEDIUM;
                decimal limit = 1;
                if (intIds.Count > batchSize)
                    limit = Math.Round((decimal)intIds.Count / batchSize, 6);

                int counterLimit = (int)Math.Ceiling(limit);
                StringBuilder queryIds = new StringBuilder();
                List<int> currentReqs = new List<int>();

                // Build the IN clause with batches
                queryIds.Append(" ( ");
                for (int i = 0; i < counterLimit; i++)
                {
                    currentReqs = intIds.Skip(i * batchSize).Take(batchSize).ToList();
                    if (i > 0)
                        queryIds.Append(" OR ");
                    if (type == 1)
                    {
                        queryIds.Append($" TRAS_RLDC_GENERATOR_SHORTFALL_MASTER_ID IN ({string.Join(", ", currentReqs)}) ");
                    }
                    else if (type == 2)
                    {
                        queryIds.Append($" TRAS_WSM_ID IN ({string.Join(", ", currentReqs)}) ");
                    }
                }
                queryIds.Append(" ) ");

                using (OracleConnection connection = new OracleConnection(connectionStr))
                {
                    connection.Direct = true;
                    connection.Open();
                    using (OracleCommand command = connection.CreateCommand())
                    {
                        try
                        {
                            StringBuilder query = new StringBuilder();
                            
                            if (type == 1) // short fall detail -- TRAS_WBES_SCHEDULE_GENERATOR_DETAILS
                            {
                                query.Append(Constants.QUERY_DELETE_TRAS_RLDC_GENERATOR_SELLERWISE_DETAIL);
                                query.Append(" where ").Append(queryIds.ToString());
                            }
                            else if (type == 2) // short fall master -- TRAS_WBES_SCHEDULE_MASTER
                            {
                                query.Append(Constants.QUERY_DELETE_TRAS_RLDC_GENERATOR_SHORTFALL_MASTER);
                                query.Append(" where ").Append(queryIds.ToString());
                            }
                            command.CommandText = query.ToString();
                            command.ExecuteNonQuery();                                                       
                        }
                        catch (OracleException ex)
                        {
                            _logger.LogError(_methodName + ":: " + ex.StackTrace + ":: " + ex.Message);
                            throw;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                _logger.LogInformation(_methodName + ":: " + e.StackTrace + ":: " + e.Message);
                throw;
            }
        }


        public void DeleteTRASGEnSpinningReserveData(int fromDate, int toDate)
        {
           string  _methodName = "DeleteTRASGEnSpinningReserveData";
            _logger.LogInformation(UtilConstants.METHOD_ENTRY + _methodName);

            try
            {
                using (OracleConnection connection = new OracleConnection(connectionStr))
                {
                    connection.Direct = true;
                    connection.Open();
                    using (OracleCommand command = connection.CreateCommand())
                    {
                        try
                        {
                            command.CommandText = Constants.QUERY_DELETE_TRAS_RLDC_GENERATOR_DETAIL_SPINNING_RESERVE;
                            command.Parameters.Add(Constants.FIELD_FROM_DATE, fromDate);
                            command.Parameters.Add(Constants.FIELD_TO_DATE, toDate);
                            command.ExecuteNonQuery();
                        }
                        catch (OracleException ex)
                        {
                            _logger.LogError(_methodName + ":: " + ex.StackTrace + ":: " + ex.Message);
                            throw ex;
                        }
                    }
                }                
            }
            catch (Exception e)
            {
                _logger.LogInformation(_methodName + ":: " + e.StackTrace + ":: " + e.Message);
                throw e;
            }
        }
    }
}
