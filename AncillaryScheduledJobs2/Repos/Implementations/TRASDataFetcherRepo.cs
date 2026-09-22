using Devart.Data.Oracle;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NOAR.INFRA.Models.DataModels;
using NOAR.INFRA.Models.ViewModels;
using NOAR.INFRA.Utilities;
using AncillaryScheduledJobs2.Repos.BaseRepo;
using AncillaryScheduledJobs2.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NOAR.INFRA.Enums;

namespace AncillaryScheduledJobs2.Repos.Implementations
{
    public class TRASDataFetcherRepo : ScheduledJobRepo, ITRASDataFetcherRepo
    {
        public TRASDataFetcherRepo(IConfiguration config, ILogger<TRASDataFetcherRepo> logger) : base(config, logger)
        {

        }
        public List<TRASCassandraBidDataModel> FetchTRASPriceVolumeCurveDAMData(int dateID)
        {
            _methodName = "FetchTRASPriceVolumeCurveDAMData";
            _logger.LogDebug(UtilConstants.METHOD_ENTRY + _methodName);
            List<TRASCassandraBidDataModel> bidDataList = new List<TRASCassandraBidDataModel>();
            try
            {
                using (OracleConnection connection = new OracleConnection(connectionStr))
                {
                    connection.Direct = true;
                    connection.Open();
                    using (OracleCommand command = connection.CreateCommand())
                    {
                        command.CommandText = UtilConstants.QUERY_GET_DAM_GENERATED_BID_DATA_FOR_CASSENDRA_PUSH;
                        command.Parameters.Add(UtilConstants.FIELD_DATE_ID, dateID);
                        using (OracleDataReader dataReader = command.ExecuteReader())
                        {
                            int blockIndex = dataReader.GetOrdinal("BLOCK_ID");
                            int dataIndexIndex = dataReader.GetOrdinal("FILE_DATA");
                            int pxidIndex = dataReader.GetOrdinal("PX_ID");
                            int trasTypeindex = dataReader.GetOrdinal("TRAS_TYPE");
                            while (dataReader.Read())
                            {
                                TRASCassandraBidDataModel fileData = new TRASCassandraBidDataModel();
                                fileData.TimeBlockID = dataReader.GetInt16(blockIndex);
                                fileData.BidData = dataReader.GetString(dataIndexIndex);
                                fileData.PX_ID = dataReader.GetString(pxidIndex);
                                fileData.TrasTypeID = dataReader.GetInt16(trasTypeindex);
                                bidDataList.Add(fileData);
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
            return bidDataList;
        }
        public List<TRASCassandraBidDataModel> FetchTRASPriceVolumeCurveRTMData(int dateID)
        {
            _methodName = "FetchTRASPriceVolumeCurveRTMData";
            _logger.LogDebug(UtilConstants.METHOD_ENTRY + _methodName);
            List<TRASCassandraBidDataModel> bidDataList = new List<TRASCassandraBidDataModel>();
            try
            {
                using (OracleConnection connection = new OracleConnection(connectionStr))
                {
                    connection.Direct = true;
                    connection.Open();
                    using (OracleCommand command = connection.CreateCommand())
                    {
                        command.CommandText = UtilConstants.QUERY_GET_RTM_GENERATED_BID_DATA_FOR_CASSENDRA_PUSH;
                        command.Parameters.Add(UtilConstants.FIELD_DATE_ID, dateID);
                        using (OracleDataReader dataReader = command.ExecuteReader())
                        {
                            int blockIndex = dataReader.GetOrdinal("BLOCK_ID");
                            int dataIndexIndex = dataReader.GetOrdinal("FILE_DATA");
                            int pxidIndex = dataReader.GetOrdinal("PX_ID");
                            int trasTypeindex = dataReader.GetOrdinal("TRAS_TYPE");
                            while (dataReader.Read())
                            {
                                TRASCassandraBidDataModel fileData = new TRASCassandraBidDataModel();
                                fileData.TimeBlockID = dataReader.GetInt16(blockIndex);
                                fileData.BidData = dataReader.GetString(dataIndexIndex);
                                fileData.PX_ID = dataReader.GetString(pxidIndex);
                                fileData.TrasTypeID = dataReader.GetInt16(trasTypeindex);
                                bidDataList.Add(fileData);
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
            return bidDataList;
        }
        public List<TRASCassandraRequirementDataModel> FetchTrasRequirement(int dateID)
        {
            _methodName = "FetchTrasRequirement";
            _logger.LogDebug(UtilConstants.METHOD_ENTRY + _methodName);
            List<TRASCassandraRequirementDataModel> listTRASCassandraRequirementDataModel = new List<TRASCassandraRequirementDataModel>();
            try
            {
                using (OracleConnection connection = new OracleConnection(connectionStr))
                {
                    connection.Direct = true;
                    connection.Open();
                    using (OracleCommand command = connection.CreateCommand())
                    {
                        command.CommandText = UtilConstants.QUERY_GET_TRAS_REQUIREMENT_DATA_FOR_CASSENDRA_PUSH;
                        command.Parameters.Add(UtilConstants.FIELD_DATE_ID, dateID);
                        using (OracleDataReader dataReader = command.ExecuteReader())
                        {
                            int requirementMwIndex = dataReader.GetOrdinal("TRAS_REQUIREMENT_MW");
                            int dateIndex = dataReader.GetOrdinal("DATE_ID");
                            int trasTypeIndex = dataReader.GetOrdinal("TRAS_TYPE");
                            int blockIndex = dataReader.GetOrdinal("TIMEBLOCK");
                            int processTypeIndex = dataReader.GetOrdinal("PROCESS_TYPE");
                            while (dataReader.Read())
                            {
                                TRASCassandraRequirementDataModel objTRASCassandraRequirementDataModel = new TRASCassandraRequirementDataModel();
                                objTRASCassandraRequirementDataModel.TrasRequirement = dataReader.GetDouble(requirementMwIndex);
                                objTRASCassandraRequirementDataModel.DateID = dataReader.GetInt32(dateIndex);
                                objTRASCassandraRequirementDataModel.TrasTypeID = dataReader.GetInt32(trasTypeIndex);
                                objTRASCassandraRequirementDataModel.TimeBlockID = dataReader.GetInt32(blockIndex);
                                objTRASCassandraRequirementDataModel.ProcessTypeID = dataReader.GetInt32(processTypeIndex);
                                listTRASCassandraRequirementDataModel.Add(objTRASCassandraRequirementDataModel);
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
            return listTRASCassandraRequirementDataModel;
        }
        public string GetTRASPushTimeFromConfig()
        {
            _methodName = "GetTRASPushTimeFromConfig";
            _logger.LogDebug(UtilConstants.METHOD_ENTRY + _methodName);
            string trasPushTime = string.Empty;
            try
            {
                using (OracleConnection connection = new OracleConnection(connectionStr))
                {
                    connection.Direct = true;
                    connection.Open();
                    using (OracleCommand command = connection.CreateCommand())
                    {
                        command.CommandText = UtilConstants.QUERY_GET_TRAS_CASSENDRA_PUSH_TIMING;
                        command.Parameters.Add(UtilConstants.FIELD_TRAS_DATA_PUSH_TIMING_TO_CASSANDRA, UtilConstants.FIELD_TRAS_DATA_PUSH_TIMING_TO_CASSANDRA);
                        using (OracleDataReader dataReader = command.ExecuteReader())
                        {
                            int valueIndex = dataReader.GetOrdinal("VALUE");
                            while (dataReader.Read())
                            {
                                trasPushTime = dataReader.GetString(valueIndex);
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
            return trasPushTime;
        }
        public List<TRASMarketSnapshotCassandraDataModel> FetchTRASMarketSnapshotReportData(int dateInt)
        {
            _methodName = "FetchTRASMarketSnapshotReportData";
            _logger.LogDebug(UtilConstants.METHOD_ENTRY + _methodName);
            List<TRASMarketSnapshotCassandraDataModel> marketSnapshotData = new List<TRASMarketSnapshotCassandraDataModel>();
            try
            {
                using (OracleConnection connection = new OracleConnection(connectionStr))
                {
                    connection.Direct = true;
                    connection.Open();

                    //UP
                    using (OracleCommand command = connection.CreateCommand())
                    {

                        command.CommandText = UtilConstants.QUERY_GET_TRAS_MARKET_SNAPSHOT_FOR_CASSANDRA_MOVE;
                        command.Parameters.Add(UtilConstants.FIELD_DATE, dateInt);
                        command.Parameters.Add(UtilConstants.FIELD_TRAS_TYPE_ID, (int)RRASType.Up);

                        using (OracleDataReader dataReader = command.ExecuteReader())
                        {
                            int DateIdIndex = dataReader.GetOrdinal("DATE_ID");
                            int TimeBlockIdIndex = dataReader.GetOrdinal("TIMEBLOCKID");
                            int TimeBlockDesIndex = dataReader.GetOrdinal("TIME_BLOCK_DESCRIPTION");
                            int TrasTypeIndex = dataReader.GetOrdinal("TRAS_TYPE");
                            int ProcessTypeIndex = dataReader.GetOrdinal("PROCESS_TYPE");
                            int TrasRequirementIndex = dataReader.GetOrdinal("TRAS_REQUIREMENT");
                            int ClearedMWIndex = dataReader.GetOrdinal("CLEARED_MW");
                            int MCPIndex = dataReader.GetOrdinal("MCP");
                            int SellBidIndex = dataReader.GetOrdinal("SELL_BID");
                            int MinMCPIndex = dataReader.GetOrdinal("MIN_MCP");

                            while (dataReader.Read())
                            {
                                TRASMarketSnapshotCassandraDataModel data = new TRASMarketSnapshotCassandraDataModel()
                                {
                                    dateId = dataReader.GetInt32(DateIdIndex),
                                    TimeBlockId = dataReader.GetInt32(TimeBlockIdIndex),
                                    TimeBlockDescription = dataReader.GetString(TimeBlockDesIndex),
                                    TrasType = dataReader.GetInt32(TrasTypeIndex),
                                    ProcessType = dataReader.GetInt32(ProcessTypeIndex),
                                    TrasRequirement = dataReader.GetDecimal(TrasRequirementIndex),
                                    ClearedMW = dataReader.GetDecimal(ClearedMWIndex),
                                    MCP = dataReader.GetDecimal(MCPIndex),
                                    SellBid = dataReader.GetDecimal(SellBidIndex),
                                    MinMCP = dataReader.GetDecimal(MinMCPIndex)

                                };
                                marketSnapshotData.Add(data);
                            }
                        }
                    }

                    // DOWN
                    using (OracleCommand command = connection.CreateCommand())
                    {

                        command.CommandText = UtilConstants.QUERY_GET_TRAS_MARKET_SNAPSHOT_FOR_CASSANDRA_MOVE;
                        command.Parameters.Add(UtilConstants.FIELD_DATE, dateInt);
                        command.Parameters.Add(UtilConstants.FIELD_TRAS_TYPE_ID, (int)RRASType.Down);

                        using (OracleDataReader dataReader = command.ExecuteReader())
                        {
                            int DateIdIndex = dataReader.GetOrdinal("DATE_ID");
                            int TimeBlockIdIndex = dataReader.GetOrdinal("TIMEBLOCKID");
                            int TimeBlockDesIndex = dataReader.GetOrdinal("TIME_BLOCK_DESCRIPTION");
                            int TrasTypeIndex = dataReader.GetOrdinal("TRAS_TYPE");
                            int ProcessTypeIndex = dataReader.GetOrdinal("PROCESS_TYPE");
                            int TrasRequirementIndex = dataReader.GetOrdinal("TRAS_REQUIREMENT");
                            int ClearedMWIndex = dataReader.GetOrdinal("CLEARED_MW");
                            int MCPIndex = dataReader.GetOrdinal("MCP");
                            int SellBidIndex = dataReader.GetOrdinal("SELL_BID");
                            int MinMCPIndex = dataReader.GetOrdinal("MIN_MCP");

                            while (dataReader.Read())
                            {
                                TRASMarketSnapshotCassandraDataModel data = new TRASMarketSnapshotCassandraDataModel()
                                {
                                    dateId = dataReader.GetInt32(DateIdIndex),
                                    TimeBlockId = dataReader.GetInt32(TimeBlockIdIndex),
                                    TimeBlockDescription = dataReader.GetString(TimeBlockDesIndex),
                                    TrasType = dataReader.GetInt32(TrasTypeIndex),
                                    ProcessType = dataReader.GetInt32(ProcessTypeIndex),
                                    TrasRequirement = dataReader.GetDecimal(TrasRequirementIndex),
                                    ClearedMW = dataReader.GetDecimal(ClearedMWIndex),
                                    MCP = dataReader.GetDecimal(MCPIndex),
                                    SellBid = dataReader.GetDecimal(SellBidIndex),
                                    MinMCP = dataReader.GetDecimal(MinMCPIndex)

                                };
                                marketSnapshotData.Add(data);
                            }
                        }
                    }
                    _logger.LogDebug(UtilConstants.METHOD_EXIT + _methodName);
                }
            }
            catch (Exception e)
            {
                _logger.LogError(_methodName + ":: " + e.StackTrace);
                throw;
            }
            return marketSnapshotData;
        }

    }
}
