using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NOAR.INFRA.Models.DataModels;
using NOAR.INFRA.Models.ViewModels;
using NOAR.INFRA.Utilities;
using AncillaryScheduledJobs2.Repos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AncillaryScheduledJobs2.Services.Impl
{
    public class TRASDataMoverService : ITRASDataMoverService
    {
        private readonly ITRASDataFetcherRepo _dataFetcherRepo;
        private readonly ITRASDataMoverRepo _dataPushRepo;
        private readonly ILogger<TRASDataMoverService> _logger;
        public TRASDataMoverService(ITRASDataFetcherRepo dataFetcherRepo, ITRASDataMoverRepo dataPushRepo, ILogger<TRASDataMoverService> logger)
        {
            _logger = logger;
            _dataFetcherRepo = dataFetcherRepo;
            _dataPushRepo = dataPushRepo;
        }

        public async Task MoveTRASApplicationData()
        {
            const string method_name = "MoveTRASApplicationData";
            _logger.LogDebug(UtilConstants.METHOD_ENTRY + method_name);
            try
            {
                DateTime currentDateTime = DateTime.UtcNow.AddMinutes(UtilConstants.UTC_IST_TIME_GAP_MINUTE);
                string strtrasPushTime = await Task.Run(() => _dataFetcherRepo.GetTRASPushTimeFromConfig());
                string[] trasPushTimings = strtrasPushTime.Split("|");
                string currentTimeHHmm = currentDateTime.ToString("HH:mm");
                string currentTimeHH = currentDateTime.ToString("HH");
                //if (trasPushTimings.Contains(currentTimeHHmm) || trasPushTimings.Contains(currentTimeHH))
                //{
                //    DateFunctionalities.getDateInNumberFormat(currentDateTime);
                //    await Task.Run(() => FetchAndMoveData(DateFunctionalities.getDateInNumberFormat(currentDateTime)));
                //}
                //else
                //{
                //    _logger.LogDebug(UtilConstants.TRAS_CASSANDRA_DATA_MOVE_TIME_NOT_VALID);
                //}
                DateFunctionalities.getDateInNumberFormat(currentDateTime);
                await Task.Run(() => FetchAndMoveData(DateFunctionalities.getDateInNumberFormat(currentDateTime)));
            }
            catch (Exception e)
            {
                _logger.LogError(e.StackTrace);
            }
            _logger.LogDebug(UtilConstants.METHOD_EXIT + method_name);
        }
        public async Task FetchAndMoveData(int date)
        {
            const string method_name = "FetchAndMoveData";
            _logger.LogDebug(UtilConstants.METHOD_ENTRY + method_name);
            try
            {
                DateTime startDate = DateFunctionalities.getDateInDateFormat(date, 0);
                DateTime endDate = startDate.AddDays(1);
                var dateIDs = new List<int>();
                for (var dt = startDate; dt <= endDate; dt = dt.AddDays(1))
                {
                    dateIDs.Add(DateFunctionalities.getDateInNumberFormat(dt));
                }

                foreach (var dateID in dateIDs)
                {
                    _logger.LogDebug("Data Fetch & Move Started for Date -" + dateID.ToString());
                    Dictionary<string, string> dataList = new Dictionary<string, string>();

                    // Fetch TRAS Genereated Bid Data for Price Curve Report
                    List<TRASCassandraBidDataModel> dayAheadBidData;
                    List<TRASCassandraBidDataModel> rtmBidData;
                    List<TRASCassandraRequirementDataModel> requirementData;
                    dayAheadBidData = await Task.Run(() => _dataFetcherRepo.FetchTRASPriceVolumeCurveDAMData(dateID));
                    rtmBidData = await Task.Run(() => _dataFetcherRepo.FetchTRASPriceVolumeCurveRTMData(dateID));
                    requirementData = await Task.Run(() => _dataFetcherRepo.FetchTrasRequirement(dateID));

                    //dateID = 20230606;
                    // Fetch TRAS Market Snapshot Data for Report
                    List<TRASMarketSnapshotCassandraDataModel> marketSnapshotData = new List<TRASMarketSnapshotCassandraDataModel>();
                    List<TRASMarketSnapshotCassandraViewModel> marketSnapshotFinalData = new List<TRASMarketSnapshotCassandraViewModel>();

                    marketSnapshotData = await Task.Run(() => _dataFetcherRepo.FetchTRASMarketSnapshotReportData(dateID));

                    foreach (var data in marketSnapshotData)
                    {
                        TRASMarketSnapshotCassandraViewModel reportdata = new TRASMarketSnapshotCassandraViewModel();
                        reportdata.dateId = DateFunctionalities.getDateInStringFormat(data.dateId);
                        reportdata.TimeBlockId = data.TimeBlockId;
                        reportdata.TimeBlockDescription = data.TimeBlockDescription;
                        reportdata.TrasType = data.TrasType;
                        reportdata.ProcessType = data.ProcessType;
                        reportdata.TrasRequirement = Decimal.Round(data.TrasRequirement, 2);
                        reportdata.ClearedMW = Decimal.Round(data.ClearedMW, 2);
                        reportdata.MCP = Decimal.Round(data.MCP, 2);
                        reportdata.SellBid = Decimal.Round(data.SellBid, 2);
                        reportdata.MinMCP = Decimal.Round(data.MinMCP, 2);
                        marketSnapshotFinalData.Add(reportdata);
                    }

                    #region AS MARKET REPORTS
                    //// Block Wise
                    //List<MarketSnapshotBlockWiseData> marketSnapshotBlockWiseData = new List<MarketSnapshotBlockWiseData>();
                    //    List<MarketSnapshotBlockWiseView> marketSnapshotBlockWiseFinalData = new List<MarketSnapshotBlockWiseView>();
                    //    marketSnapshotBlockWiseData = await Task.Run(() => _dataFetcherRepo.FetchTRASMarketSnapshotBlockWiseData(dateID));
                    //    foreach (var data in marketSnapshotBlockWiseData)
                    //    {
                    //    MarketSnapshotBlockWiseView reportdata = new MarketSnapshotBlockWiseView();
                    //    reportdata.Date_Id = DateFunctionalities.getDateInStringFormat(data.Date_Id);
                    //    reportdata.Tras_Type = data.Tras_Type;
                    //    reportdata.Block_Id = data.Block_Id;
                    //    reportdata.Time_Block_Desc = data.Time_Block_Desc;
                    //    reportdata.Region_Id = data.Region_Id;
                    //    reportdata.Dam_Sell_Bid_MW = data.Dam_Sell_Bid_MW;
                    //    reportdata.Rtm_Sell_Bid_MW = data.Rtm_Sell_Bid_MW;
                    //    reportdata.Dam_Cleared_Volume_MW = data.Dam_Cleared_Volume_MW;
                    //    reportdata.Rtm_Cleared_Volume_MW = data.Rtm_Cleared_Volume_MW;
                    //    reportdata.Dam_MCP = data.Dam_MCP;
                    //    reportdata.Rtm_MCP = data.Rtm_MCP;
                    //    marketSnapshotBlockWiseFinalData.Add(reportdata);
                    //    }

                    //    //Day Wise
                    //    List<MarketSnapshotDayWiseData> marketSnapshotDayWiseData = new List<MarketSnapshotDayWiseData>();
                    //    List<MarketSnapshotDayWiseView> marketSnapshotDayWiseFinalData = new List<MarketSnapshotDayWiseView>();
                    //    marketSnapshotDayWiseData = await Task.Run(() => _dataFetcherRepo.FetchMarketSnapshotDayWiseData(dateID, dateID));
                    //    foreach (var data in marketSnapshotDayWiseData)
                    //    {
                    //    MarketSnapshotDayWiseView reportdata = new MarketSnapshotDayWiseView();
                    //    reportdata.Date_Id = DateFunctionalities.getDateInStringFormat(data.Date_Id);
                    //    reportdata.Tras_Type = data.Tras_Type;
                    //    reportdata.Region_Id = data.Region_Id;
                    //    reportdata.Dam_Sell_Bid_MWh = (data.Dam_Sell_Bid_MW / 4);
                    //    reportdata.Rtm_Sell_Bid_MWh = (data.Rtm_Sell_Bid_MW / 4);
                    //    reportdata.Dam_Cleared_Volume_MWh = (data.Dam_Cleared_Volume_MW / 4);
                    //    reportdata.Rtm_Cleared_Volume_MWh = (data.Rtm_Cleared_Volume_MW / 4);
                    //    reportdata.Dam_MCP = data.Dam_MCP;
                    //    reportdata.Rtm_MCP = data.Rtm_MCP;
                    //    marketSnapshotDayWiseFinalData.Add(reportdata);
                    //    }

                    //    // Monthly
                    //    List<MarketSnapshotMonthWiseData> marketSnapshotMonthlyData = new List<MarketSnapshotMonthWiseData>();
                    //    List<MarketSnapshotMonthWiseView> marketSnapshotMonthlyFinalData = new List<MarketSnapshotMonthWiseView>();
                    //    marketSnapshotMonthlyData = await Task.Run(() => _dataFetcherRepo.FetchTRASMarketSnapshotMonthlyData(dateID, dateID));
                    //    foreach (var data in marketSnapshotMonthlyData)
                    //    {
                    //        MarketSnapshotMonthWiseView reportdata = new MarketSnapshotMonthWiseView();
                    //        reportdata.Month = data.Month;
                    //        reportdata.Tras_Type = data.Tras_Type;
                    //        reportdata.Region_Id = data.Region_Id;
                    //        reportdata.Dam_Sell_Bid_MWh = (data.Dam_Sell_Bid_MW / 4);
                    //        reportdata.Rtm_Sell_Bid_MWh = (data.Rtm_Sell_Bid_MW / 4);
                    //        reportdata.Dam_Cleared_Volume_MWh = (data.Dam_Cleared_Volume_MW / 4);
                    //        reportdata.Rtm_Cleared_Volume_MWh = (data.Rtm_Cleared_Volume_MW / 4);
                    //        reportdata.Dam_MCP = data.Dam_MCP;
                    //        reportdata.Rtm_MCP = data.Rtm_MCP;
                    //        marketSnapshotMonthlyFinalData.Add(reportdata);
                    //    }
                    //PUSH TRAS Market Snapshot Data for Report
                    //    if (marketSnapshotMonthlyFinalData != null && marketSnapshotMonthlyFinalData.Count() > 0)
                    //        dataList.Add(UtilConstants.KEY_TRAS_MARKET_SNAPSHOT_MONTHLY_DATA + '_' + dateID.ToString(), JsonConvert.SerializeObject(marketSnapshotMonthlyFinalData));
                    //if (marketSnapshotBlockWiseFinalData != null && marketSnapshotBlockWiseFinalData.Count() > 0)
                    //    dataList.Add(UtilConstants.KEY_TRAS_MARKET_SNAPSHOT_BLOCK_DATA + '_' + dateID.ToString(), JsonConvert.SerializeObject(marketSnapshotBlockWiseFinalData));
                    //if (marketSnapshotDayWiseFinalData != null && marketSnapshotDayWiseFinalData.Count() > 0)
                    //    dataList.Add(UtilConstants.KEY_TRAS_MARKET_SNAPSHOT_DAY_DATA + '_' + dateID.ToString(), JsonConvert.SerializeObject(marketSnapshotDayWiseFinalData));

                    #endregion

                    // PUSH TRAS Genereated Bid Data for Price Curve Report
                    if (dayAheadBidData != null && dayAheadBidData.Count() > 0)
                        dataList.Add(UtilConstants.KEY_TRAS_DAM_PRICE_VOLUME_CURVE_DATA + '_' + dateID.ToString(), JsonConvert.SerializeObject(dayAheadBidData));
                    if (rtmBidData != null && rtmBidData.Count() > 0)
                        dataList.Add(UtilConstants.KEY_TRAS_RTM_PRICE_VOLUME_CURVE_DATA + '_' + dateID.ToString(), JsonConvert.SerializeObject(rtmBidData));
                    if (requirementData != null && requirementData.Count() > 0)
                        dataList.Add(UtilConstants.KEY_TRAS_REQUIREMENT_DATA + '_' + dateID.ToString(), JsonConvert.SerializeObject(requirementData));

                    // PUSH Market Snapshot Report Data
                    if (marketSnapshotFinalData != null && marketSnapshotFinalData.Count() > 0)
                        dataList.Add(UtilConstants.KEY_TRAS_MARKET_SNAPSHOT_DATA + '_' + dateID.ToString(), JsonConvert.SerializeObject(marketSnapshotFinalData));

                    if (dataList.Count > 0)
                        await Task.Run(() => _dataPushRepo.MoveTRASDataToCassandra(dataList));
                    _logger.LogDebug("Data Fetch & Move Ended for Date -" + dateID.ToString());
                }
            }
            catch (Exception e)
            {
                _logger.LogError(e.StackTrace);
            }
            _logger.LogDebug(UtilConstants.METHOD_EXIT + method_name);
        }

        public async Task TRASGeneratorScheduleDataRemoveService()
        {
            const string method_name = "TRASGeneratorScheduleDataRemoveService";
            _logger.LogDebug(UtilConstants.METHOD_ENTRY + method_name);
            try
            {
                //fetching start and end date of past to past month
                var(startDate,endDate) = await Task.Run(() => GetPastMonthDateRange(2));
                int startDateInt = Convert.ToInt32(startDate);
                int endDateInt = Convert.ToInt32(endDate);

                //id selection part

                //master table Ids
                List<string> masterIds = await Task.Run(() => _dataPushRepo.GetTRASRldcGeneratorScheduleIds(2, startDateInt, endDateInt));
                
                //data delete part                
                if (masterIds.Count > 0)
                {
                    //delete detail Table data - TRAS_WBES_SCHEDULE_GENERATOR_DETAILS // ID = 1
                    await Task.Run(() => _dataPushRepo.DeleteTRASRldcGeneratorScheduleData(1, masterIds));
                    //delete master table data - TRAS_WBES_SCHEDULE_MASTER // ID = 2
                    await Task.Run(() => _dataPushRepo.DeleteTRASRldcGeneratorScheduleData(2, masterIds));
                }               
                //delete spinning table data - TRAS_RLDC_GENERATOR_DETAIL_SPINNING_RESERVE 
                //await Task.Run(() => _dataPushRepo.DeleteTRASGEnSpinningReserveData(startDateInt, endDateInt));
                
            }
            catch (Exception e)
            {
                _logger.LogError(e.StackTrace);
            }
            _logger.LogDebug(UtilConstants.METHOD_EXIT + method_name);
        }

        private static (string StartDate, string EndDate) GetPastMonthDateRange(int monthsAgo)
        {
            DateTime today = DateTime.Today;
            DateTime targetMonth = today.AddMonths(-monthsAgo);

            DateTime startDate = new DateTime(targetMonth.Year, targetMonth.Month, 1);
            DateTime endDate = startDate.AddMonths(1).AddDays(-1);

            return (startDate.ToString("yyyyMMdd"), endDate.ToString("yyyyMMdd"));
        }
    }
}
