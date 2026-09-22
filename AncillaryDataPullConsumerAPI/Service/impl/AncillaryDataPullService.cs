using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using NOAR.INFRA.Enums;
using NOAR.INFRA.HelperModels;
using NOAR.INFRA.Models.DataModels;
using NOAR.INFRA.Models.DataModels.Ancillary;
using NOAR.INFRA.Models.ViewModels;
using NOAR.INFRA.Models.ViewModels.WBESIntegration;
using NOAR.INFRA.Repo;
using NOAR.INFRA.Service;
using NOAR.INFRA.Services;
using NOAR.INFRA.Utilities;
using IAncillaryDataPullService = AncillaryDataPullConsumerAPI.Service.IAncillaryDataPullService;
using IAncillaryRepo = AncillaryDataPullConsumerAPI.Repositories.IAncillaryDataPullRepo;
using InfraIAncillaryRepo = NOAR.INFRA.Repo.IAncillaryRepo;
//using System.IO;
namespace AncillaryDataPullConsumerAPI.Services.impl
{
    public class AncillaryDataPullService : IAncillaryDataPullService
    {
        ILogger<AncillaryDataPullService> _logger;
        private readonly IKafkaRequestRepo _kafkaRequestRepo;
        private readonly IAncillaryRepo _ancillaryRepo;
        private IAncillaryActivityLogService _ancillaryActivityLog;
        private readonly ILogMonitoringService _logMonitoringService;
        internal string moduleName = "AncillaryDataPullService";
        private ITRASAncillaryRepo _trasAncillaryRepo;
        private readonly ITimeblockService _timeblockService;
        private readonly IWbesEndPointService _wbesEndPointService;
        private readonly ShortfallRegionUsers _configShortfallUsers;
        private IConfigValueRepo _configValueRepo;
        private readonly IAncillaryWbesApiService _ancillaryWbesApiService;
        private readonly InfraIAncillaryRepo _infraIAncillaryRepo;
        private readonly IAncillaryService _ancillaryService;
        private readonly TrasCentralizedWbesIntegration _wbesPullGNASchedule;
        public AncillaryDataPullService(ILogger<AncillaryDataPullService> logger, IKafkaRequestRepo kafkaRequestRepo, IAncillaryRepo ancillaryRepo,
             ILogMonitoringService logMonitoringService, IAncillaryActivityLogService ancillaryActivityLog, ITRASAncillaryRepo trasAncillaryRepo
            , ITimeblockService timeblockService, IOptions<ShortfallRegionUsers> configShortfallUsers, IWbesEndPointService wbesEndPointService
            , IConfigValueRepo configValueRepo, IAncillaryWbesApiService ancillaryWbesApiService, InfraIAncillaryRepo infraIAncillaryRepo, IAncillaryService ancillaryService, IOptions<TrasCentralizedWbesIntegration> wbesPullGNASchedule)
        {
            _logger = logger;
            _kafkaRequestRepo = kafkaRequestRepo;
            _ancillaryRepo = ancillaryRepo;
            _logMonitoringService = logMonitoringService;
            _ancillaryActivityLog = ancillaryActivityLog;
            _trasAncillaryRepo = trasAncillaryRepo;
            _timeblockService = timeblockService;
            _configShortfallUsers = configShortfallUsers.Value;
            _wbesEndPointService = wbesEndPointService;
            _configValueRepo = configValueRepo;
            _ancillaryWbesApiService = ancillaryWbesApiService;
            _infraIAncillaryRepo = infraIAncillaryRepo;
            _ancillaryService = ancillaryService;
            _wbesPullGNASchedule = wbesPullGNASchedule.Value;
        }


        public async Task SaveAncillaryGeneratorShortfallData(TRASShortfallKafkaRequestModel ancillaryShortfallKafkaModel, string topicName)
        {
            //Shortfall Dashboard
            const string methodName = "SaveAncillaryGeneratorShortfallData";
            string logMessage = UtilConstants.METHOD_ENTRY + methodName + "for topic - " + topicName;
            _logger.LogInformation(logMessage);
            await Task.Run(() => _logMonitoringService.SaveAuditLogMonitoring(moduleName, topicName, ancillaryShortfallKafkaModel.ReqId, logMessage, logMessage, "", (int)LogMonitoringSeverity.Success, ancillaryShortfallKafkaModel.ReqId));
            KafkaRequestModel kafkaData;
            try
            {
                // Request monitoring
                kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.Ancillary,
                    (int)KafkaRequestStatus.InProgress, topicName, Guid.Parse(ancillaryShortfallKafkaModel.ReqId), "", ancillaryShortfallKafkaModel.ReqId,
                    ancillaryShortfallKafkaModel, false);
                await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));
                logMessage = methodName + " In progress for topic - " + topicName;
                // Log Monitoring
                await Task.Run(() => _logMonitoringService.SaveAuditLogMonitoring(moduleName, topicName, ancillaryShortfallKafkaModel.ReqId, logMessage, logMessage, "", (int)LogMonitoringSeverity.Success, ancillaryShortfallKafkaModel.ReqId));

                List<URLDetails> urlDetailsList = new List<URLDetails>();
                URLDetails urlDetails = new URLDetails();

                //if (topicName == UtilConstants.TOPIC_TRAS_ERLDC_GENERATOR_DATA)
                //{
                //    urlDetails.UserName = _configShortfallUsers.ERLDCGeneratorUserName;
                //    urlDetails.Password = _configShortfallUsers.ERLDCGeneratorPassword;
                //    urlDetails.RegionId = 1;
                //    // Save activity log to Pull History table
                //    TRASGeneratorShortfallPullHistoryActivityModel shortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                //    {
                //        PullStatus = 1, // do not make to 1 if already 1
                //        DateId = ancillaryShortfallKafkaModel.DateId,
                //        RevisionNo = ancillaryShortfallKafkaModel.RevisionNo,
                //        ER_PullStartTime = DateFunctionalities.GetPrintLogTime(),
                //        TopicName = topicName
                //    };
                //    await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(shortfallData));
                //}
                //else if (topicName == UtilConstants.TOPIC_TRAS_WRLDC_GENERATOR_DATA)
                //{
                //    urlDetails.UserName = _configShortfallUsers.WRLDCGeneratorUserName;
                //    urlDetails.Password = _configShortfallUsers.WRLDCGeneratorPassword;
                //    urlDetails.RegionId = 5;
                //    TRASGeneratorShortfallPullHistoryActivityModel shortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                //    {
                //        PullStatus = 1, // do not make to 1 if already 1
                //        DateId = ancillaryShortfallKafkaModel.DateId,
                //        RevisionNo = ancillaryShortfallKafkaModel.RevisionNo,
                //        WR_PullStartTime = DateFunctionalities.GetPrintLogTime(),
                //        TopicName = topicName
                //    };
                //    await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(shortfallData));
                //}
                //else if (topicName == UtilConstants.TOPIC_TRAS_NRLDC_GENERATOR_DATA)
                //{
                //    urlDetails.UserName = _configShortfallUsers.NRLDCGeneratorUserName;
                //    urlDetails.Password = _configShortfallUsers.NRLDCGeneratorPassword;
                //    urlDetails.RegionId = 3;
                //    TRASGeneratorShortfallPullHistoryActivityModel shortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                //    {
                //        PullStatus = 1, // do not make to 1 if already 1
                //        DateId = ancillaryShortfallKafkaModel.DateId,
                //        RevisionNo = ancillaryShortfallKafkaModel.RevisionNo,
                //        NR_PullStartTime = DateFunctionalities.GetPrintLogTime(),
                //        TopicName = topicName
                //    };
                //    await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(shortfallData));
                //}
                //else if (topicName == UtilConstants.TOPIC_TRAS_SRLDC_GENERATOR_DATA)
                //{
                //    urlDetails.UserName = _configShortfallUsers.SRLDCGeneratorUserName;
                //    urlDetails.Password = _configShortfallUsers.SRLDCGeneratorPassword;
                //    urlDetails.RegionId = 4;
                //    TRASGeneratorShortfallPullHistoryActivityModel shortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                //    {
                //        PullStatus = 1, // do not make to 1 if already 1
                //        DateId = ancillaryShortfallKafkaModel.DateId,
                //        RevisionNo = ancillaryShortfallKafkaModel.RevisionNo,
                //        SR_PullStartTime = DateFunctionalities.GetPrintLogTime(),
                //        TopicName = topicName
                //    };
                //    await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(shortfallData));
                //}
                //else if (topicName == UtilConstants.TOPIC_TRAS_NERLDC_GENERATOR_DATA)
                //{
                //    urlDetails.UserName = _configShortfallUsers.NERLDCGeneratorUserName;
                //    urlDetails.Password = _configShortfallUsers.NERLDCGeneratorPassword;
                //    urlDetails.RegionId = 2;
                //    TRASGeneratorShortfallPullHistoryActivityModel shortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                //    {
                //        PullStatus = 1, // do not make to 1 if already 1
                //        DateId = ancillaryShortfallKafkaModel.DateId,
                //        RevisionNo = ancillaryShortfallKafkaModel.RevisionNo,
                //        NER_PullStartTime = DateFunctionalities.GetPrintLogTime(),
                //        TopicName = topicName
                //    };
                //    await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(shortfallData));
                //}
                //else 

                if (topicName == UtilConstants.TOPIC_TRAS_CENTRAL_WBES_GENERATOR_DATA)
                {
                    urlDetails.UserName = "NA";
                    urlDetails.Password = "NA";
                    urlDetails.RegionId = -1;
                    TRASGeneratorShortfallPullHistoryActivityModel shortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                    {
                        PullStatus = 1, // do not make to 1 if already 1
                        DateId = ancillaryShortfallKafkaModel.DateId,
                        ER_PullStartTime = DateFunctionalities.GetPrintLogTime(),
                        TopicName = topicName,
                    }
                ;
                    await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(shortfallData, ancillaryShortfallKafkaModel.CurrentDatePullId));

                    if (ancillaryShortfallKafkaModel.TimeBlockID == 95 || ancillaryShortfallKafkaModel.TimeBlockID == 96)
                    {
                        int nextDayDateId = 0;
                        DateTime nextDayDate = DateFunctionalities.getDateInDateFormat(ancillaryShortfallKafkaModel.DateId, 0).AddDays(1);
                        nextDayDateId = DateFunctionalities.getDateInNumberFormat(nextDayDate);

                        TRASGeneratorShortfallPullHistoryActivityModel nextDateShortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                        {
                            PullStatus = 1, // do not make to 1 if already 1
                            DateId = nextDayDateId,
                            ER_PullStartTime = DateFunctionalities.GetPrintLogTime(),
                            TopicName = topicName
                        };
                        await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(nextDateShortfallData, ancillaryShortfallKafkaModel.NextDatePullId));
                    }
                }

                bool isPullSuccess = false;
                if (topicName != UtilConstants.TOPIC_TRAS_CENTRAL_WBES_GENERATOR_DATA)
                {
                    isPullSuccess = await Task.Run(() => FetchAndSaveAncillaryGeneratorData(urlDetails, topicName, ancillaryShortfallKafkaModel, false));
                }
                else
                {
                    //To-Do call WBES Centralized API and save data
                    isPullSuccess = await Task.Run(() => FetchAndSaveAncillaryGeneratorData(urlDetails, topicName, ancillaryShortfallKafkaModel, true));
                }
                //TRASGeneratorShortfallPullHistoryActivityModel finalShortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                //{
                //    PullStatus = 2,
                //    DateId = ancillaryShortfallKafkaModel.DateId,
                //    RevisionNo = ancillaryShortfallKafkaModel.RevisionNo,
                //    PullEndTime = DateFunctionalities.GetPrintLogTime(),
                //    PullStatusDescription = isPullSuccess ? "Success" : "Failed",
                //    TopicName = UtilConstants.TOPIC_TRAS_CENTRAL_WBES_GENERATOR_DATA,
                //    WbesRevisionNo = ancillaryShortfallKafkaModel.WbesRevisionNo,
                //    WbesSchedulePublishTime = ancillaryShortfallKafkaModel.WbesPublishTime
                //};
                //await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(finalShortfallData));

                //if I know this is TB 95 and 96, then I can insert one row in log history


            }
            catch (Exception e)
            {
                kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.Ancillary,
                  (int)KafkaRequestStatus.Completed, topicName, Guid.Parse(ancillaryShortfallKafkaModel.ReqId), "", ancillaryShortfallKafkaModel.ReqId,
                  ancillaryShortfallKafkaModel, true, (int)KafkaResponseStatus.Failed, e.Message);
                await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));
                await Task.Run(() => _logMonitoringService.SaveAuditLogMonitoring(moduleName, topicName, ancillaryShortfallKafkaModel.ReqId, e.Message, e.StackTrace, "", (int)LogMonitoringSeverity.Failure, ancillaryShortfallKafkaModel.ReqId));
            }
        }
        private async Task<bool> FetchAndSaveAncillaryGeneratorData(URLDetails urlDetail, string topicName, TRASShortfallKafkaRequestModel ancillaryShortfallKafkaModel, bool isCentralized = false)
        {
            const string methodName = "FetchAndSaveAncillaryGeneratorData";
            string logMessage = UtilConstants.METHOD_ENTRY + methodName + "for topic - " + topicName;
            _logger.LogInformation(logMessage);
            await Task.Run(() => _logMonitoringService.SaveAuditLogMonitoring(moduleName, topicName, ancillaryShortfallKafkaModel.ReqId, logMessage, logMessage, ancillaryShortfallKafkaModel.CreatedBy, (int)LogMonitoringSeverity.Success, ancillaryShortfallKafkaModel.ReqId));
            KafkaRequestModel kafkaData;
            string errorMessage = null;
            bool isPushSuccess = false;
            string wbesPullEnabled = string.Empty;
            string wbesPullStartTime = string.Empty;
            string wbesPullEndTime = string.Empty;
            Tuple<string,int> result = null;
            try
            {
                wbesPullEnabled = await Task.Run(() => _configValueRepo.GetConfigValueByKey("TRAS_WBES_PULL"));
                if (!string.IsNullOrEmpty(wbesPullEnabled) && wbesPullEnabled.ToLower() == "yes")
                {
                    // Request monitoring
                    kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.Ancillary,
                    (int)KafkaRequestStatus.InProgress, topicName, Guid.Parse(ancillaryShortfallKafkaModel.ReqId), ancillaryShortfallKafkaModel.CreatedBy, ancillaryShortfallKafkaModel.ReqId,
                    ancillaryShortfallKafkaModel, false);
                    await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));
                    logMessage = methodName + " In progress for topic - " + topicName;
                    // Log Monitoring
                    await Task.Run(() => _logMonitoringService.SaveAuditLogMonitoring(moduleName, topicName, ancillaryShortfallKafkaModel.ReqId, logMessage, logMessage, ancillaryShortfallKafkaModel.CreatedBy, (int)LogMonitoringSeverity.Success, ancillaryShortfallKafkaModel.ReqId));
                    int dateId = ancillaryShortfallKafkaModel.DateId;

                    //int revisionNo = ancillaryShortfallKafkaModel.RevisionNo;
                    string regionURL = _wbesEndPointService.getWBESRldcGeneratorAPIsURL(urlDetail.RegionId);
                    string Uri = string.Empty;

                    //Current Time block Finding
                    List<TimeBlocks> timeBlocks = await _timeblockService.GetAllTimeBlocks();
                    DateTime currentTime = DateTime.UtcNow.AddMinutes(UtilConstants.UTC_IST_TIME_GAP_MINUTE);
                    TimeSpan interval = currentTime.Subtract(currentTime.Date);
                    int intervalTime = interval.Hours * 100 + interval.Minutes;
                    int is_latest = 0;
                    bool isPrevWbesVersionReceived = false;
                    if (timeBlocks.Exists(x => intervalTime >= x.StartTimeInt && intervalTime <= x.EndTimeInt))
                    {
                        int currentTimeBlock = timeBlocks.Where(x => intervalTime >= x.StartTimeInt && intervalTime <= x.EndTimeInt).Select(t => t.Id).FirstOrDefault();
                        int loopCount = 1;
                        for (int x = 0; x < loopCount; x++)
                        {
                            string currDate = dateId.ToString();
                            string urlCurrDate = DateFunctionalities.getDateInDashStringFormat(dateId);
                            //Uri = string.Format(@"{0}WebAccess/GetNOARDataForGenerator?USER={1}&PASS={2}&DATE={3}", regionURL,
                            //urlDetail.UserName, urlDetail.Password, urlCurrDate);
                            //AncillaryShortfallModels result = new AncillaryShortfallModels();
                            TrasWbesGenScheduleModel generatorScheduleResult = new TrasWbesGenScheduleModel();
                            List<EmergencyGeneratorScheduleRepoModel> emergencyScheduleDataList = new List<EmergencyGeneratorScheduleRepoModel>();
                            List<TRASGeneratorsMappingDataViewModel> trasREGeneratorsMappingDataModelList = new List<TRASGeneratorsMappingDataViewModel>();
                            trasREGeneratorsMappingDataModelList = await Task.Run(() => _infraIAncillaryRepo.GetTRASAllGeneratorsMappingData());
                            trasREGeneratorsMappingDataModelList = trasREGeneratorsMappingDataModelList.Where(x => x.FuelType == "Solar Power" || x.FuelType == "Wind Power").ToList();
                            TRASIntraStateGeneratorPullModel intraStateGeneratorPullData = new TRASIntraStateGeneratorPullModel();

                            List<string> acronymList = new List<string>();
                            acronymList = await Task.Run(() => _infraIAncillaryRepo.GetGeneratorShortfallEmergencyMappingData());
                            //TrasWbesGenScheduleModel wbesPrevScheduleData = await Task.Run(() => _infraIAncillaryRepo.GetPrevFullSchdRevisionNo(dateId));
                            int wbesPullCount = await Task.Run(() => _infraIAncillaryRepo.GetWbesSchedulePullCount(dateId,currentTimeBlock));

                            try
                            {
                                if (!isCentralized)
                                {
                                    //using (var httpClientHandler = new HttpClientHandler())
                                    //{
                                    //    // Return true to allow certificates that are untrusted/invalid
                                    //    httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => { return true; };
                                    //    using (var _httpClient = new HttpClient(httpClientHandler))
                                    //    {
                                    //        _httpClient.Timeout = TimeSpan.FromSeconds(30);
                                    //        string response = await _httpClient.GetStringAsync(Uri);
                                    //        if (!string.IsNullOrEmpty(response))
                                    //        {
                                    //            result = JsonConvert.DeserializeObject<AncillaryShortfallModels>(response);
                                    //            //moved code to section-abcd
                                    //        }
                                    //        else
                                    //        {
                                    //            string exceptionMessage = $"{methodName} - Shortfall data fetch & save failed for - " + urlDetail.UserName + ". Re trial no. - " + (i + 1).ToString() + " - " + Uri;
                                    //            _logger.LogError(exceptionMessage);
                                    //            SaveRLDCActivityStatus(topicName, false, ancillaryShortfallKafkaModel, exceptionMessage);
                                    //            TRASGeneralExceptionModel fetchException = new TRASGeneralExceptionModel()
                                    //            {
                                    //                ExecTime = DateFunctionalities.GetPrintLogTime(),
                                    //                DateID = dateId,
                                    //                ExceptionType = $"{methodName} - Shortfall fetch & save failed for - " + urlDetail.UserName + ". Re trial no. - " + (i + 1).ToString(),
                                    //                ExceptionMessage = exceptionMessage,
                                    //                ExceptionCategoryID = (int)TrasGeneralExceptionEnum.SHORTFALL_PULL_JOB
                                    //            };
                                    //            await _ancillaryActivityLog.SaveTRASGeneralExecptionActivityLog(fetchException);
                                    //            isPushSuccess = false;
                                    //        }
                                    //    }
                                    //}
                                }
                                else
                                {
                                    //result = await _ancillaryWbesApiService.FetchGeneratorSchedulWbesCentral(dateId);
                                    //var id = await _trasAncillaryRepo.SaveWbesGenScheduleRawJSON(JsonConvert.SerializeObject(result), dateId, "", (int)APIType.WBES_GEN_SCHEDULE_DATA);

                                    //get wbes schedule pull start time
                                    wbesPullStartTime = DateFunctionalities.GetPrintLogTime();

                                    TrasCentralizedWbesIntegration integrationDetails = new TrasCentralizedWbesIntegration();
                                    integrationDetails.BaseUrl = _wbesPullGNASchedule.BaseUrl;
                                    integrationDetails.ApiKey = _wbesPullGNASchedule.ApiKey;
                                    integrationDetails.UserName = _wbesPullGNASchedule.UserName;
                                    integrationDetails.Password = _wbesPullGNASchedule.Password;

                                    result = await _ancillaryWbesApiService.FetchWbesGeneratorExternalSchedulData(dateId, acronymList, integrationDetails);

                                    //get wbes schedule pull end time
                                    wbesPullEndTime = DateFunctionalities.GetPrintLogTime();

                                    //var id2 = await _trasAncillaryRepo.SaveWbesGenScheduleRawJSON(strResponse, dateId, "", (int)APIType.WBES_GEN_EXTERNAL_SCHEDULE_DATA);

                                    //string strData = await _ancillaryWbesApiService.FetchWbesGeneratorFullScheduleData(dateId);
                                    //var id3 = await _trasAncillaryRepo.SaveWbesGenScheduleRawJSON(strData, dateId, "", (int)APIType.WBES_GEN_FULL_SCHEDULE_DATA);

                                    //string remcData = await _ancillaryWbesApiService.FetchWbesRemcGeneratorExternalSchedulData(dateId);
                                    //var id4 = await _trasAncillaryRepo.SaveWbesGenScheduleRawJSON(remcData, dateId, "", (int)APIType.WBES_REMC_GEN_SCHEDULE_DATA);

                                    //string intraStateData = await _ancillaryWbesApiService.GetIntrastatedata(dateId);

                                    try
                                    {
                                        //strResponse = load with sample json data
                                        //for local debugging start
                                        //string filePath = "SampleWbesScheduleData.json";
                                        //var strResponse = File.ReadAllText(filePath);
                                        //for local debugging end

                                        if (!string.IsNullOrEmpty(result.Item1) && result.Item1 != "NO DATA")
                                        {
                                            var data = JsonConvert.DeserializeObject<ResponseModel<TrasWbesGenScheduleModel>>(result.Item1);
                                            generatorScheduleResult = data.ResponseBody;
                                            int wbesRevisionNo = 0;
                                            string wbesSchedulePublishedTime = string.Empty;

                                            string wbesPublishTimeString = string.Empty;


                                            //then map with new model (DC, RmpUp, Ramp Down, Tech Min, NetSchedule, acronym
                                            if (generatorScheduleResult != null)
                                            {
                                                wbesRevisionNo = generatorScheduleResult.FullSchdRevisionNo;
                                                wbesSchedulePublishedTime = generatorScheduleResult.SchedulePublishedTime.ToString();

                                                ancillaryShortfallKafkaModel.WbesRevisionNo = wbesRevisionNo;
                                                ancillaryShortfallKafkaModel.WbesPublishTime = wbesSchedulePublishedTime;

                                                // Or format the time as a string, e.g. "HH:mm:ss"
                                                wbesPublishTimeString = generatorScheduleResult.SchedulePublishedTime.ToString("HH:mm");

                                                TimeSpan wbesPublishTime = TimeSpan.ParseExact(wbesPublishTimeString, @"hh\:mm", CultureInfo.InvariantCulture);
                                                TimeSpan currTimeBlockStartTime = TimeSpan.ParseExact(ancillaryShortfallKafkaModel.TimeblockStartTime, @"hh\:mm", CultureInfo.InvariantCulture);

                                                if (wbesPublishTime > currTimeBlockStartTime)
                                                {
                                                    is_latest = 1;
                                                }
                                                int prevWbesRevNo = await Task.Run(() => _trasAncillaryRepo.GetTRASGeneratorPullActiveWbesRevision(dateId));

                                                if (prevWbesRevNo == wbesRevisionNo)
                                                {
                                                    isPrevWbesVersionReceived = true;
                                                }

                                                if (generatorScheduleResult.GroupWiseDataList != null && generatorScheduleResult.GroupWiseDataList.Count > 0)
                                                {
                                                    foreach (var item in generatorScheduleResult.GroupWiseDataList)
                                                    {
                                                        EmergencyGeneratorScheduleRepoModel emergencyScheduleDataModel = new EmergencyGeneratorScheduleRepoModel();
                                                        if (item.DeclarationList != null && item.DeclarationList.Count > 0)
                                                        {
                                                            int declarationDataThermalIndex = item.DeclarationList.FindIndex(x => x.UnitAcronym == item.Acronym);
                                                            if (declarationDataThermalIndex < 0)
                                                                declarationDataThermalIndex = item.DeclarationList.FindIndex(x => x.UtilAcronym == item.Acronym);
                                                            //Bypass GAMA1603, SUGEN_GUVNL, NTPCFDBGPS, NTPCFDBSPOT_RF  as these generators data will come from intra state api 
                                                            var declarationDataGASIndex = item.DeclarationList.FindIndex(x => x.UnitAcronym == item.Acronym && x.UnitAcronym != "GAMA1603" && x.UnitAcronym != "SUGEN_GUVNL" && x.UnitAcronym != "NTPCFDBGPS" && x.UnitAcronym != "NTPCFDBSPOT_RF");
                                                            if (declarationDataThermalIndex > -1)
                                                            {
                                                                var declarationListThermalData = item.DeclarationList[declarationDataThermalIndex];
                                                                if (declarationListThermalData.DeclarationData != null)
                                                                {
                                                                    var declarationThermalData = declarationListThermalData.DeclarationData;
                                                                    if (declarationListThermalData.GeneratorTypeName == "THERMAL")
                                                                    {
                                                                        if (declarationThermalData.ThermalDCJsonData != null && item.NetScheduleSummary != null)
                                                                        {
                                                                            List<decimal> techMinPercent = new List<decimal>();
                                                                            for (int i = 0; i < 96; i++)
                                                                            {
                                                                                //NLCEXP,NLCTS2EXP,NLCIIST1,NLCIIST2 for these thermal generators tech min percent should be 65%.
                                                                                if (declarationListThermalData.UtilAcronym == "NLCEXP" || declarationListThermalData.UtilAcronym == "NLCTS2EXP" ||
                                                                                    declarationListThermalData.UtilAcronym == "NLCIIST1" || declarationListThermalData.UtilAcronym == "NLCIIST2")
                                                                                {
                                                                                    techMinPercent.Add(65);
                                                                                }
                                                                                //for other genertors tech min percent should be 55%.
                                                                                else
                                                                                {
                                                                                    techMinPercent.Add(55);
                                                                                }

                                                                            }
                                                                            emergencyScheduleDataModel.RampUp = declarationThermalData.ThermalDCJsonData.RampUpAmount;
                                                                            emergencyScheduleDataModel.RampDown = declarationThermalData.ThermalDCJsonData.RampDnAmount;
                                                                            emergencyScheduleDataModel.TechMin = declarationThermalData.ThermalDCJsonData.TechminAmount;
                                                                            //emergencyScheduleDataModel.TechMin = declarationData.ThermalDCJsonData.SCEDNormativeAmount;
                                                                            emergencyScheduleDataModel.DC = declarationThermalData.ThermalDCJsonData.OnBarSCEDAmount;
                                                                            emergencyScheduleDataModel.ACRONYM = !string.IsNullOrEmpty(declarationListThermalData.UnitAcronym) ? declarationListThermalData.UnitAcronym : declarationListThermalData.UtilAcronym;
                                                                            emergencyScheduleDataModel.NetSchedule = item.NetScheduleSummary.TotalNetSchdAmount;
                                                                            emergencyScheduleDataModel.ThermalScedNormativeAmount = declarationThermalData.ThermalDCJsonData.SCEDNormativeAmount;
                                                                            emergencyScheduleDataModel.TECH_MIN_PERCENT = techMinPercent;
                                                                            emergencyScheduleDataModel.DC_ONBAR_OC = declarationThermalData.ThermalDCJsonData.SellerInpOnbarAmount;
                                                                            emergencyScheduleDataModel.DC_OFFBAR = declarationThermalData.ThermalDCJsonData.SellerInpOffbarAmount;
                                                                            emergencyScheduleDataList.Add(emergencyScheduleDataModel);
                                                                        }
                                                                        else
                                                                        {
                                                                            var acronym = !string.IsNullOrEmpty(declarationListThermalData.UnitAcronym) ? declarationListThermalData.UnitAcronym : declarationListThermalData.UtilAcronym;
                                                                            _logger.LogError(methodName + " Error - " + "No Schedule Data Found for Generator - " + acronym);
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                            if (declarationDataGASIndex > -1)
                                                            {
                                                                var declarationListGASData = item.DeclarationList[declarationDataGASIndex];
                                                                if (declarationListGASData.DeclarationData != null)
                                                                {
                                                                    var declarationGASData = declarationListGASData.DeclarationData;
                                                                    if (declarationListGASData.GeneratorTypeName == "GAS")
                                                                    {
                                                                        if (declarationGASData.GasDCJsonData != null)
                                                                        {
                                                                            if (declarationGASData.GasDCJsonData.GasDCFuelLevelJsonData != null)
                                                                            {
                                                                                var fuelLevelData = declarationGASData.GasDCJsonData.GasDCFuelLevelJsonData;
                                                                                List<decimal> rampUpList = new List<decimal>();
                                                                                List<decimal> rampDownList = new List<decimal>();
                                                                                List<decimal> DCList = new List<decimal>();
                                                                                decimal rampData = 0;
                                                                                for (int i = 0; i < 96; i++)
                                                                                {
                                                                                    //if (fuelLevelData.SCEDOnbarCCAmount[i] + fuelLevelData.SCEDOnbarOCAmount[i] == 0)
                                                                                    //{
                                                                                    //    rampUpData = 0;
                                                                                    //    rampDownData = 0;
                                                                                    //}
                                                                                    //else
                                                                                    //{
                                                                                    //    rampUpData = Math.Round(((fuelLevelData.CombinedRampUpAmount[i])
                                                                                    //   * (fuelLevelData.SCEDOnbarCCAmount[i]) + (fuelLevelData.OpenRampUpAmount[i] * fuelLevelData.SCEDOnbarOCAmount[i]))
                                                                                    //   / (fuelLevelData.SCEDOnbarCCAmount[i] + fuelLevelData.SCEDOnbarOCAmount[i]), 2);

                                                                                    //    rampDownData = Math.Round(((fuelLevelData.CombinedRampDnAmount[i])
                                                                                    //* (fuelLevelData.SCEDOnbarCCAmount[i]) + (fuelLevelData.OpenRampDnAmount[i] * fuelLevelData.SCEDOnbarOCAmount[i]))
                                                                                    // / (fuelLevelData.SCEDOnbarCCAmount[i] + fuelLevelData.SCEDOnbarOCAmount[i]), 2);

                                                                                    //}
                                                                                    if (fuelLevelData.SCEDOnbarCCAmount[i] > 0 && fuelLevelData.SCEDOnbarOCAmount[i] == 0)
                                                                                    {
                                                                                        rampUpList.Add(fuelLevelData.CombinedRampUpAmount[i]);
                                                                                        rampDownList.Add(fuelLevelData.CombinedRampDnAmount[i]);
                                                                                    }
                                                                                    else if (fuelLevelData.SCEDOnbarCCAmount[i] == 0 && fuelLevelData.SCEDOnbarOCAmount[i] > 0)
                                                                                    {
                                                                                        rampUpList.Add(fuelLevelData.OpenRampUpAmount[i]);
                                                                                        rampDownList.Add(fuelLevelData.OpenRampDnAmount[i]);
                                                                                    }
                                                                                    else if (fuelLevelData.SCEDOnbarCCAmount[i] > 0 && fuelLevelData.SCEDOnbarOCAmount[i] > 0)
                                                                                    {
                                                                                        rampData = Math.Min(fuelLevelData.OpenRampUpAmount[i], fuelLevelData.OpenRampDnAmount[i]) + Math.Min(fuelLevelData.CombinedRampUpAmount[i], fuelLevelData.CombinedRampDnAmount[i]);
                                                                                        rampUpList.Add(rampData);
                                                                                        rampDownList.Add(rampData);
                                                                                    }
                                                                                    else if (fuelLevelData.SCEDOnbarCCAmount[i] == 0 && fuelLevelData.SCEDOnbarOCAmount[i] == 0)
                                                                                    {
                                                                                        rampUpList.Add(0);
                                                                                        rampDownList.Add(0);
                                                                                    }

                                                                                    decimal DCData = fuelLevelData.SCEDOnbarCCAmount[i] + fuelLevelData.SCEDOnbarOCAmount[i];

                                                                                    //rampUpList.Add(rampUpData);
                                                                                    //rampDownList.Add(rampDownData);
                                                                                    DCList.Add(DCData);
                                                                                }
                                                                                emergencyScheduleDataModel.RampUp = rampUpList;
                                                                                emergencyScheduleDataModel.RampDown = rampDownList;
                                                                                emergencyScheduleDataModel.DC = DCList;
                                                                                emergencyScheduleDataModel.ACRONYM = declarationListGASData.UnitAcronym;
                                                                                emergencyScheduleDataModel.NetSchedule = item.NetScheduleSummary.TotalNetSchdAmount;
                                                                                emergencyScheduleDataModel.SCEDOnbarCCAmount = fuelLevelData.SCEDOnbarCCAmount;
                                                                                emergencyScheduleDataModel.SCEDOnbarOCAmount = fuelLevelData.SCEDOnbarOCAmount;
                                                                                emergencyScheduleDataModel.DC_ONBAR_OC = fuelLevelData.SellerDCOpenAmount;
                                                                                emergencyScheduleDataModel.DC_OFFBAR = fuelLevelData.SellerDCOffbarAmount;
                                                                                emergencyScheduleDataModel.DC_ONBAR_CC = fuelLevelData.SellerDCCombinedAmount;
                                                                                emergencyScheduleDataList.Add(emergencyScheduleDataModel);
                                                                            }
                                                                            if (declarationGASData.GasDCJsonData.GasDCStationLevelJsonData != null)
                                                                            {
                                                                                var stationLevelData = declarationGASData.GasDCJsonData.GasDCStationLevelJsonData;

                                                                                List<decimal> techMinList = new List<decimal>();
                                                                                List<decimal> techMinPercent = new List<decimal>();
                                                                                for (int i = 0; i < 96; i++)
                                                                                {
                                                                                    decimal techMinData = stationLevelData.StationSCEDNormativeCCAmount[i] + stationLevelData.StationSCEDNormativeOCAmount[i];
                                                                                    //RGPPL_RLNG,RGPPL_MSEB,RGPPL_RF for these gas generators tech min will be 62%
                                                                                    if (declarationListGASData.UnitAcronym == "RGPPL_RLNG" || declarationListGASData.UnitAcronym == "RGPPL_MSEB" || declarationListGASData.UnitAcronym == "RGPPL_RF")
                                                                                    {
                                                                                        techMinList.Add((techMinData * 62) / 100);
                                                                                        techMinPercent.Add(62);
                                                                                    }
                                                                                    //LKPLPHASE2_RLNG,LANCOTANJORE,DGEN for these gas generators tech min will be 50%
                                                                                    else if (declarationListGASData.UnitAcronym == "LANCOTANJORE" || declarationListGASData.UnitAcronym == "DGEN")
                                                                                    {
                                                                                        techMinList.Add((techMinData * 50) / 100);
                                                                                        techMinPercent.Add(50);
                                                                                    }
                                                                                    //for remaining gas generators tech min will be 55%
                                                                                    else
                                                                                    {
                                                                                        techMinList.Add((techMinData * 55) / 100);
                                                                                        techMinPercent.Add(55);
                                                                                    }

                                                                                }
                                                                                emergencyScheduleDataModel.TechMin = techMinList;
                                                                                emergencyScheduleDataModel.TECH_MIN_PERCENT = techMinPercent;
                                                                            }
                                                                            else
                                                                            {
                                                                                var acronym = declarationListGASData.UnitAcronym;
                                                                                _logger.LogError(methodName + " Error - " + "No Schedule Data Found for Generator - " + acronym);
                                                                            }
                                                                        }
                                                                        else
                                                                        {
                                                                            var acronym = !string.IsNullOrEmpty(declarationListGASData.UnitAcronym) ? declarationListGASData.UnitAcronym : declarationListGASData.UtilAcronym;
                                                                            _logger.LogError(methodName + " Error - " + "No Schedule Data Found for Generator - " + acronym);
                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        var acronym = item.Acronym;
                                                                        _logger.LogError(methodName + " Error - " + "Generator - " + acronym + " is not valid for Emergency Despatch");
                                                                    }
                                                                }
                                                            }
                                                            if (declarationDataThermalIndex < 0 && declarationDataGASIndex < 0)
                                                            {
                                                                var acronym = item.Acronym;
                                                                _logger.LogError(methodName + " Error - " + "No Schedule Data Found for Generator - " + acronym);
                                                            }
                                                        }
                                                        else if (trasREGeneratorsMappingDataModelList.Where(x => x.Acronym == item.Acronym).ToList().Count > 0)
                                                        {

                                                            emergencyScheduleDataModel.ACRONYM = item.Acronym;
                                                            emergencyScheduleDataModel.NetSchedule = item.NetScheduleSummary.TotalNetSchdAmount;
                                                            emergencyScheduleDataList.Add(emergencyScheduleDataModel);
                                                        }
                                                        else if (item.Acronym == "GAMA1603" || item.Acronym == "SUGEN_GUVNL" || item.Acronym == "NTPCFDBGPS" || item.Acronym == "NTPCFDBSPOT_RF")
                                                        {
                                                            emergencyScheduleDataModel.ACRONYM = item.Acronym;
                                                            if (item.NetScheduleSummary != null)
                                                            {
                                                                if (item.NetScheduleSummary.NetSchdDataList != null && item.NetScheduleSummary.NetSchdDataList.Count > 0)
                                                                {
                                                                    int scucIndex = item.NetScheduleSummary.NetSchdDataList.FindIndex(x => x.EnergyScheduleTypeName == "SCUC");
                                                                    if (scucIndex > -1)
                                                                    {
                                                                        emergencyScheduleDataModel.NetSchedule = item.NetScheduleSummary.NetSchdDataList[scucIndex].NetSchdAmount;
                                                                    }
                                                                }
                                                            }
                                                            emergencyScheduleDataList.Add(emergencyScheduleDataModel);
                                                        }
                                                        else
                                                        {
                                                            var acronym = item.Acronym;
                                                            _logger.LogError(methodName + " Error - " + "No Schedule Data Found for Generator - " + acronym);
                                                        }


                                                    }
                                                }
                                                else
                                                {
                                                    _logger.LogError(methodName + " Error - " + "No Schedule Data Found");
                                                }

                                            }
                                            else
                                            {
                                                _logger.LogError(methodName + " Error - " + "No Schedule Data Found");
                                            }
                                        }
                                        else
                                        {
                                            //WBES PULL FAILED
                                            if (wbesPullCount >= 2)
                                            {
                                                await Task.Run(() => _ancillaryService.SameRevNoNotification(-1, currentTimeBlock, dateId));
                                            }
                                        }

                                    }
                                    catch (Exception ex)
                                    {
                                        _logger.LogError(methodName + " Error - " + ex.Message + " - " + ex.StackTrace);
                                        throw new Exception(methodName + " Error - " + ex.Message + " - " + ex.StackTrace);
                                    }
                                }


                                //section-abcd after http-get response additional code start
                                if (!isPrevWbesVersionReceived && emergencyScheduleDataList.Count > 0)
                                {
                                    using (TransactionScope ts = ExtensionMethods.getTransactionScopeInstance())
                                    {
                                        //List<AncillaryShortfallArchiveModel> ancillaryShortfallArchiveModelList = new List<AncillaryShortfallArchiveModel>();
                                        //foreach (var sellerWiseDetailsList in result.sellerWiseDetailsList)
                                        //{
                                        //    AncillaryShortfallArchiveModel ancillaryShortfallArchiveModel = new AncillaryShortfallArchiveModel();
                                        //    ancillaryShortfallArchiveModel.DATE = currDate;
                                        //    ancillaryShortfallArchiveModel.FULL_SCHD_REVISION_NO = result.fullschdRevisionNo;
                                        //    ancillaryShortfallArchiveModel.SCHEDULE_REMARKS = result.scheduleRemarks;
                                        //    ancillaryShortfallArchiveModel.API_REMARKS = result.apiRemarks;
                                        //    ancillaryShortfallArchiveModel.SCHEDULE_PUBLISHED_TIME = result.schedulePublishedTime;
                                        //    ancillaryShortfallArchiveModel.ACRONYM = sellerWiseDetailsList.Acronym;

                                        //    ancillaryShortfallArchiveModel.NET_SCHD_SUMM_AS_SHORTFALL = sellerWiseDetailsList.NetScheduleSummary.AS_SHORTFALL;
                                        //    ancillaryShortfallArchiveModel.NET_SCHD_SUMM_AS_EMERGENCY = sellerWiseDetailsList.NetScheduleSummary.AS_EMERGENCY;
                                        //    ancillaryShortfallArchiveModel.NET_SCHD_SUMM_SCED = sellerWiseDetailsList.NetScheduleSummary.SCED;
                                        //    ancillaryShortfallArchiveModel.NET_SCHD_SUMM_MBAS_DAM_IEX = sellerWiseDetailsList.NetScheduleSummary.MBAS_DAM_IEX;
                                        //    ancillaryShortfallArchiveModel.NET_SCHD_SUMM_MBAS_DAM_PXI = sellerWiseDetailsList.NetScheduleSummary.MBAS_DAM_PXI;
                                        //    ancillaryShortfallArchiveModel.NET_SCHD_SUMM_MBAS_DAM_HPX = sellerWiseDetailsList.NetScheduleSummary.MBAS_DAM_HPX;
                                        //    ancillaryShortfallArchiveModel.NET_SCHD_SUMM_MBAS_RTM_IEX = sellerWiseDetailsList.NetScheduleSummary.MBAS_RTM_IEX;
                                        //    ancillaryShortfallArchiveModel.NET_SCHD_SUMM_MBAS_RTM_PXI = sellerWiseDetailsList.NetScheduleSummary.MBAS_RTM_PXI;
                                        //    ancillaryShortfallArchiveModel.NET_SCHD_SUMM_MBAS_RTM_HPX = sellerWiseDetailsList.NetScheduleSummary.MBAS_RTM_HPX;
                                        //    ancillaryShortfallArchiveModel.NET_SCHD_SUMM_NET_TOTAL = sellerWiseDetailsList.NetScheduleSummary.NET_Total;

                                        //    ancillaryShortfallArchiveModel.DEC_DET_ACRONYM = sellerWiseDetailsList.DeclarationDetails.SellerAcr;
                                        //    ancillaryShortfallArchiveModel.DEC_DET_SELLER_ONBAR_INPUT = sellerWiseDetailsList.DeclarationDetails.SellerOnbarInput;
                                        //    ancillaryShortfallArchiveModel.DEC_DET_NORMATIVE_DC_ONBAR = sellerWiseDetailsList.DeclarationDetails.NormativeDCOnbar;
                                        //    ancillaryShortfallArchiveModel.DEC_DET_DC_ONBAR_FOR_SCHD = sellerWiseDetailsList.DeclarationDetails.DCOnBarForSchd;
                                        //    ancillaryShortfallArchiveModel.DEC_DET_DC_OFF_BAR = sellerWiseDetailsList.DeclarationDetails.DCOffBar;
                                        //    ancillaryShortfallArchiveModel.DEC_DET_SELLER_DC_TOTAL = sellerWiseDetailsList.DeclarationDetails.SellerDCTotal;
                                        //    ancillaryShortfallArchiveModel.DEC_DET_RAMP_UP = sellerWiseDetailsList.DeclarationDetails.RampUp;
                                        //    ancillaryShortfallArchiveModel.DEC_DET_RAMP_DOWN = sellerWiseDetailsList.DeclarationDetails.RampDown;
                                        //    ancillaryShortfallArchiveModel.DEC_DET_TECH_MIN = sellerWiseDetailsList.DeclarationDetails.Techmin;
                                        //    ancillaryShortfallArchiveModel.DEC_DET_COMMENTS = sellerWiseDetailsList.DeclarationDetails.Comments;
                                        //    ancillaryShortfallArchiveModel.DEC_DET_REVISION_NO = sellerWiseDetailsList.DeclarationDetails.RevisionNo;
                                        //    ancillaryShortfallArchiveModel.REGION_ID = urlDetail.RegionId;
                                        //    ancillaryShortfallArchiveModel.ARCHIVE_REVISION_NO = newRevNo;
                                        //    ancillaryShortfallArchiveModel.IS_ACTIVE = 1;
                                        //    ancillaryShortfallArchiveModelList.Add(ancillaryShortfallArchiveModel);
                                        //}

                                        // await Task.Run(() => _ancillaryRepo.UpdateAncillaryShortfallArchiveData(urlDetail.RegionId, currDate));
                                        // await Task.Run(() => _ancillaryRepo.SaveAncillaryShortfallArchiveData(ancillaryShortfallArchiveModelList));


                                        if (!isCentralized)
                                        {
                                            //await Task.Run(() => _ancillaryRepo.DeleteAncillaryShortfallData(urlDetail.RegionId, currDate));
                                            //int trasRLDCGeneratorMasterId = await Task.Run(() => _ancillaryRepo.SaveAncillaryShortfallMasterData(result, urlDetail.RegionId, 1, newRevNo));
                                            //await Task.Run(() => _ancillaryRepo.SaveAncillaryShortfallData(result.sellerWiseDetailsList, trasRLDCGeneratorMasterId));
                                        }
                                        else
                                        {
                                            Dictionary<int, int> parentDataList = new Dictionary<int, int>();
                                            //for (int j = 1; j <= 5; j++)
                                            //{
                                            //    await Task.Run(() => _ancillaryRepo.DeleteAncillaryShortfallData(j, currDate));
                                            //    int trasRLDCGeneratorMasterId = await Task.Run(() => _ancillaryRepo.SaveAncillaryShortfallMasterData(result, j, 1, newRevNo));
                                            //    parentDataList.Add(j, trasRLDCGeneratorMasterId);
                                            //}
                                            await Task.Run(() => _ancillaryRepo.DeleteAncillaryShortfallData(-1, currDate));
                                            int trasRLDCGeneratorMasterId = await Task.Run(() => _ancillaryRepo.SaveGeneratorScheduleMasterData(generatorScheduleResult, -1, 1));
                                            parentDataList.Add(-1, trasRLDCGeneratorMasterId);


                                            List<TRASwbesNoarMappingModel> mappingDataList = await Task.Run(() => _infraIAncillaryRepo.GetAllNoarWbesMappingList());
                                            //await Task.Run(() => _ancillaryRepo.SaveCentralizedGeneratorScheduleData(result.sellerWiseDetailsList, parentDataList, mappingDataList));
                                            await Task.Run(() => _ancillaryRepo.SaveEmergencyGeneratorScheduleData(emergencyScheduleDataList, parentDataList, mappingDataList));

                                            if (((currentTimeBlock == 95 || currentTimeBlock == 96) && loopCount == 2) || (currentTimeBlock != 95 && currentTimeBlock != 96))
                                            {
                                                var effectiveTimeBlockId = currentTimeBlock;
                                                if (currentTimeBlock == 95)
                                                {
                                                    effectiveTimeBlockId = 1;
                                                }
                                                else if (currentTimeBlock == 96)
                                                {
                                                    effectiveTimeBlockId = 2;
                                                }
                                                else
                                                {
                                                    effectiveTimeBlockId = currentTimeBlock + 2;

                                                }
                                                await Task.Run(() => _ancillaryRepo.DelsertGeneratorScheduleDataForSpinningReserve(dateId, effectiveTimeBlockId));

                                            }

                                        }


                                        ts.Complete();
                                    }


                                    //save success into tras despatch exception table and history tables
                                    //SaveRLDCActivityStatus(topicName, true, ancillaryShortfallKafkaModel, string.Empty);
                                    TRASGeneralExceptionModel trasException = new TRASGeneralExceptionModel()
                                    {
                                        ExecTime = DateFunctionalities.GetPrintLogTime(),
                                        DateID = dateId,
                                        ExceptionType = methodName + " completed",
                                        ExceptionMessage = "WBES Generator Schedule Pull Successfull",
                                        ExceptionCategoryID = (int)TrasGeneralExceptionEnum.SHORTFALL_PULL_JOB
                                    };
                                    await _ancillaryActivityLog.SaveTRASGeneralExecptionActivityLog(trasException);
                                    isPushSuccess = true;

                                }

                                //section-abcd after http-get response additional code end
                            }
                            catch (Exception ex)
                            {

                                if (ex.InnerException != null)
                                {
                                    errorMessage = $"{ex.Message} {ex.InnerException}";
                                }
                                else
                                {
                                    errorMessage = ex.Message;
                                }

                                _logger.LogError("There is some problem while fetching data from WBES. Please try again in some time. - " + errorMessage);
                                string exceptionMessage = $"{methodName} - process failed. - " + ex.Message + " - " + Uri;
                                //SaveRLDCActivityStatus(topicName, false, ancillaryShortfallKafkaModel, exceptionMessage);
                                TRASGeneralExceptionModel fetchException = new TRASGeneralExceptionModel()
                                {
                                    ExecTime = DateFunctionalities.GetPrintLogTime(),
                                    DateID = dateId,
                                    ExceptionType = $"{methodName} process failed. ",
                                    ExceptionMessage = exceptionMessage,
                                    ExceptionCategoryID = (int)TrasGeneralExceptionEnum.SHORTFALL_PULL_JOB
                                };
                                await _ancillaryActivityLog.SaveTRASGeneralExecptionActivityLog(fetchException);
                                isPushSuccess = false;
                            }


                            //loop again for next date
                            //
                            TRASGeneratorShortfallPullHistoryActivityModel finalShortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                            {
                                PullStatus = 2,
                                DateId = dateId,
                                PullEndTime = DateFunctionalities.GetPrintLogTime(),
                                PullStatusDescription = isPrevWbesVersionReceived ? "WBES Pull Aborted" : isPushSuccess ? "WBES Pull Success" : "WBES Pull Failed",
                                TopicName = UtilConstants.TOPIC_TRAS_CENTRAL_WBES_GENERATOR_DATA,
                                WbesRevisionNo = ancillaryShortfallKafkaModel.WbesRevisionNo,
                                WbesSchedulePublishTime = ancillaryShortfallKafkaModel.WbesPublishTime,
                                IS_LATEST = is_latest,
                                WBES_PULL_START_TIME = wbesPullStartTime,
                                WBES_PULL_END_TIME = wbesPullEndTime,
                                WBES_PULL_ATTEMPT_COUNT = result.Item2
                            };
                            await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(finalShortfallData, x == 0 ? ancillaryShortfallKafkaModel.CurrentDatePullId : ancillaryShortfallKafkaModel.NextDatePullId));


                            //if full schd rev no is the same as prev full schd rev no send email & sms alert
                            if (is_latest != 1 && wbesPullCount >= 2 && !string.IsNullOrEmpty(result.Item1) && result.Item1 != "NO DATA")
                            {
                                await Task.Run(() => _ancillaryService.SameRevNoNotification(generatorScheduleResult.FullSchdRevisionNo, currentTimeBlock, dateId));
                            }

                            if ((currentTimeBlock == 95 || currentTimeBlock == 96) && loopCount == 1)
                            {
                                DateTime nextDayDate = DateFunctionalities.getDateInDateFormat(dateId, 0).AddDays(1);
                                dateId = DateFunctionalities.getDateInNumberFormat(nextDayDate);
                                loopCount = 2;
                            }


                        }

                        //Logging to Kafka for shortfall pull completion
                        kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.Ancillary,
                           (int)KafkaRequestStatus.Completed, topicName, Guid.Parse(ancillaryShortfallKafkaModel.ReqId), ancillaryShortfallKafkaModel.CreatedBy, ancillaryShortfallKafkaModel.ReqId,
                           ancillaryShortfallKafkaModel, true, (int)KafkaResponseStatus.Successful);
                        await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));

                        logMessage = UtilConstants.METHOD_EXIT + "  wbes api pull process completed for topic - " + topicName;
                        await Task.Run(() => _logMonitoringService.SaveAuditLogMonitoring(moduleName, topicName, ancillaryShortfallKafkaModel.ReqId, logMessage, logMessage, ancillaryShortfallKafkaModel.CreatedBy, (int)LogMonitoringSeverity.Success, ancillaryShortfallKafkaModel.ReqId));

                        //Logging to Kafka for shortfall config UPSERT Start
                        kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.Ancillary,
                           (int)KafkaRequestStatus.Completed, topicName, Guid.Parse(ancillaryShortfallKafkaModel.ReqId), ancillaryShortfallKafkaModel.CreatedBy, ancillaryShortfallKafkaModel.ReqId,
                           ancillaryShortfallKafkaModel, true, (int)KafkaResponseStatus.Successful);
                        await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));

                        logMessage = UtilConstants.METHOD_EXIT + " Shortfall Data Config value Upsert Started for topic - " + topicName;
                        await Task.Run(() => _logMonitoringService.SaveAuditLogMonitoring(moduleName, topicName, ancillaryShortfallKafkaModel.ReqId, logMessage, logMessage, ancillaryShortfallKafkaModel.CreatedBy, (int)LogMonitoringSeverity.Success, ancillaryShortfallKafkaModel.ReqId));

                        _logger.LogError("Shortfall Data Config value Upsert Started for topic - " + topicName);
                        try
                        {
                            // INSERT / UPDATE DATA INTO SHORTFALL DATA CINFIG TABLE
                            using (TransactionScope ts = ExtensionMethods.getTransactionScopeInstance())
                            {
                                int regionID = 0;
                                //if (topicName == UtilConstants.TOPIC_TRAS_ERLDC_GENERATOR_DATA)
                                //{
                                //    regionID = (int)RegionalWise.ER;
                                //}
                                //else if (topicName == UtilConstants.TOPIC_TRAS_WRLDC_GENERATOR_DATA)
                                //{
                                //    regionID = (int)RegionalWise.WR;
                                //}
                                //else if (topicName == UtilConstants.TOPIC_TRAS_NRLDC_GENERATOR_DATA)
                                //{
                                //    regionID = (int)RegionalWise.NR;
                                //}
                                //else if (topicName == UtilConstants.TOPIC_TRAS_SRLDC_GENERATOR_DATA)
                                //{
                                //    regionID = (int)RegionalWise.SR;
                                //}
                                //else if (topicName == UtilConstants.TOPIC_TRAS_NERLDC_GENERATOR_DATA)
                                //{
                                //    regionID = (int)RegionalWise.NER;
                                //}

                                //if (currentTimeBlock == 95)
                                //{
                                //    //DateTime nextDayDate = DateFunctionalities.getDateInDateFormat(dateId, 0).AddDays(1);
                                //    //int nextDayDateId = DateFunctionalities.getDateInNumberFormat(nextDayDate);                                    

                                //    if (topicName == UtilConstants.TOPIC_TRAS_CENTRAL_WBES_GENERATOR_DATA)
                                //    {
                                //        //await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataConfig(dateId, 1, 1));
                                //        //await Task.Run(() => _trasAncillaryRepo.InsertTrasGeneratorPreviousNetScheduleData(dateId, 1, 1));

                                //        //await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataConfig(dateId, 1, 2));
                                //        //await Task.Run(() => _trasAncillaryRepo.InsertTrasGeneratorPreviousNetScheduleData(dateId, 1, 2));

                                //        //await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataConfig(dateId, 1, 3));
                                //        //await Task.Run(() => _trasAncillaryRepo.InsertTrasGeneratorPreviousNetScheduleData(dateId, 1, 3));

                                //        //await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataConfig(dateId, 1, 4));
                                //        //await Task.Run(() => _trasAncillaryRepo.InsertTrasGeneratorPreviousNetScheduleData(dateId, 1, 4));

                                //        //await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataConfig(dateId, 1, 5));
                                //        //await Task.Run(() => _trasAncillaryRepo.InsertTrasGeneratorPreviousNetScheduleData(dateId, 1, 5));

                                //        await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataConfig(dateId, 1, -1));
                                //        await Task.Run(() => _trasAncillaryRepo.InsertTrasGeneratorPreviousNetScheduleData(dateId, 1, -1));
                                //    }
                                //    else
                                //    {
                                //        await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataConfig(dateId, 1, regionID));
                                //        await Task.Run(() => _trasAncillaryRepo.InsertTrasGeneratorPreviousNetScheduleData(dateId, 1, regionID));
                                //    }
                                //}
                                //else if (currentTimeBlock == 96)
                                //{
                                //    //DateTime nextDayDate = DateFunctionalities.getDateInDateFormat(dateId, 0).AddDays(1);
                                //    //int nextDayDateId = DateFunctionalities.getDateInNumberFormat(nextDayDate);


                                //    if (topicName == UtilConstants.TOPIC_TRAS_CENTRAL_WBES_GENERATOR_DATA)
                                //    {
                                //        //await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataConfig(dateId, 2, 1));
                                //        //await Task.Run(() => _trasAncillaryRepo.InsertTrasGeneratorPreviousNetScheduleData(dateId, 2, 1));

                                //        //await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataConfig(dateId, 2, 2));
                                //        //await Task.Run(() => _trasAncillaryRepo.InsertTrasGeneratorPreviousNetScheduleData(dateId, 2, 2));

                                //        //await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataConfig(dateId, 2, 3));
                                //        //await Task.Run(() => _trasAncillaryRepo.InsertTrasGeneratorPreviousNetScheduleData(dateId, 2, 3));

                                //        //await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataConfig(dateId, 2, 4));
                                //        //await Task.Run(() => _trasAncillaryRepo.InsertTrasGeneratorPreviousNetScheduleData(dateId, 2, 4));

                                //        //await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataConfig(dateId, 2, 5));
                                //        //await Task.Run(() => _trasAncillaryRepo.InsertTrasGeneratorPreviousNetScheduleData(dateId, 2, 5));

                                //        await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataConfig(dateId, 2, -1));
                                //        await Task.Run(() => _trasAncillaryRepo.InsertTrasGeneratorPreviousNetScheduleData(dateId, 2, -1));

                                //    }
                                //    else
                                //    {
                                //        await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataConfig(dateId, 2, regionID));
                                //        await Task.Run(() => _trasAncillaryRepo.InsertTrasGeneratorPreviousNetScheduleData(dateId, 2, regionID));
                                //    }
                                //}
                                //else
                                //{
                                //    if (topicName == UtilConstants.TOPIC_TRAS_CENTRAL_WBES_GENERATOR_DATA)
                                //    {
                                //        //await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataConfig(dateId, currentTimeBlock, 1));
                                //        //await Task.Run(() => _trasAncillaryRepo.InsertTrasGeneratorPreviousNetScheduleData(dateId, currentTimeBlock + 2, 1));

                                //        //await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataConfig(dateId, currentTimeBlock, 2));
                                //        //await Task.Run(() => _trasAncillaryRepo.InsertTrasGeneratorPreviousNetScheduleData(dateId, currentTimeBlock + 2, 2));

                                //        //await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataConfig(dateId, currentTimeBlock, 3));
                                //        //await Task.Run(() => _trasAncillaryRepo.InsertTrasGeneratorPreviousNetScheduleData(dateId, currentTimeBlock + 2, 3));

                                //        //await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataConfig(dateId, currentTimeBlock, 4));
                                //        //await Task.Run(() => _trasAncillaryRepo.InsertTrasGeneratorPreviousNetScheduleData(dateId, currentTimeBlock + 2, 4));

                                //        //await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataConfig(dateId, currentTimeBlock, 5));
                                //        //await Task.Run(() => _trasAncillaryRepo.InsertTrasGeneratorPreviousNetScheduleData(dateId, currentTimeBlock + 2, 5));

                                //        await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataConfig(dateId, currentTimeBlock, -1));
                                //        await Task.Run(() => _trasAncillaryRepo.InsertTrasGeneratorPreviousNetScheduleData(dateId, currentTimeBlock + 2, -1));

                                //    }
                                //    else
                                //    {
                                //        await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataConfig(dateId, currentTimeBlock, regionID));
                                //        await Task.Run(() => _trasAncillaryRepo.InsertTrasGeneratorPreviousNetScheduleData(dateId, currentTimeBlock + 2, regionID));
                                //    }
                                //}
                                ts.Complete();

                                //Logging to Kafka for shortfall config UPSERT End
                                _logger.LogError("Shortfall Data Config value Upsert Ended for topic - " + topicName);
                                kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.Ancillary,
                                (int)KafkaRequestStatus.Completed, topicName, Guid.Parse(ancillaryShortfallKafkaModel.ReqId), ancillaryShortfallKafkaModel.CreatedBy, ancillaryShortfallKafkaModel.ReqId,
                                ancillaryShortfallKafkaModel, true, (int)KafkaResponseStatus.Successful);
                                await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));

                                logMessage = UtilConstants.METHOD_EXIT + " Shortfall Data Config value Upsert Ended for topic - " + topicName;
                                await Task.Run(() => _logMonitoringService.SaveAuditLogMonitoring(moduleName, topicName, ancillaryShortfallKafkaModel.ReqId, logMessage, logMessage, ancillaryShortfallKafkaModel.CreatedBy, (int)LogMonitoringSeverity.Success, ancillaryShortfallKafkaModel.ReqId));
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError("Error in Shortfall Data Config value Upsert for topic - " + topicName);
                            _logger.LogError("Error in " + methodName + " :: " + ex.StackTrace + " :: " + ex.Message);

                            //Logging to Kafka for shortfall config UPSERT Failure
                            kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.Ancillary,
                           (int)KafkaRequestStatus.Completed, topicName, Guid.Parse(ancillaryShortfallKafkaModel.ReqId), ancillaryShortfallKafkaModel.CreatedBy, ancillaryShortfallKafkaModel.ReqId,
                           ancillaryShortfallKafkaModel, true, (int)KafkaResponseStatus.Failed);
                            await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));

                            logMessage = UtilConstants.METHOD_EXIT + " Shortfall Data Config failed for topic - " + topicName;
                            await Task.Run(() => _logMonitoringService.SaveAuditLogMonitoring(moduleName, topicName, ancillaryShortfallKafkaModel.ReqId, ex.Message, logMessage, ancillaryShortfallKafkaModel.CreatedBy, (int)LogMonitoringSeverity.Failure, ancillaryShortfallKafkaModel.ReqId));

                            //save into tras despatch exception table
                            TRASGeneralExceptionModel trasException = new TRASGeneralExceptionModel()
                            {
                                ExecTime = DateFunctionalities.GetPrintLogTime(),
                                DateID = ancillaryShortfallKafkaModel.DateId,
                                ExceptionType = methodName + " process failed.",
                                ExceptionMessage = "Error Details" + " - " + ex.Message,
                                ExceptionCategoryID = (int)TrasGeneralExceptionEnum.SHORTFALL_PULL_JOB
                            };
                            await _ancillaryActivityLog.SaveTRASGeneralExecptionActivityLog(trasException);
                        }
                        //END
                    }
                }
                else
                {
                    throw new Exception("WBES Pull is not enabled. Please contact system admin.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error in " + methodName + " :: " + ex.StackTrace + " :: " + ex.Message);

                kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.Ancillary,
                   (int)KafkaRequestStatus.Completed, topicName, Guid.Parse(ancillaryShortfallKafkaModel.ReqId), ancillaryShortfallKafkaModel.CreatedBy, ancillaryShortfallKafkaModel.ReqId,
                   ancillaryShortfallKafkaModel, true, (int)KafkaResponseStatus.Failed);
                await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));

                logMessage = UtilConstants.METHOD_EXIT + " shortfall pull process failed for topic - " + topicName;
                await Task.Run(() => _logMonitoringService.SaveAuditLogMonitoring(moduleName, topicName, ancillaryShortfallKafkaModel.ReqId, ex.Message, logMessage, ancillaryShortfallKafkaModel.CreatedBy, (int)LogMonitoringSeverity.Failure, ancillaryShortfallKafkaModel.ReqId));

                //save into tras despatch exception table
                TRASGeneralExceptionModel trasException = new TRASGeneralExceptionModel()
                {
                    ExecTime = DateFunctionalities.GetPrintLogTime(),
                    DateID = ancillaryShortfallKafkaModel.DateId,
                    ExceptionType = methodName + " process failed.",
                    ExceptionMessage = "Error Details" + " - " + ex.Message,
                    ExceptionCategoryID = (int)TrasGeneralExceptionEnum.SHORTFALL_PULL_JOB
                };
                await _ancillaryActivityLog.SaveTRASGeneralExecptionActivityLog(trasException);
            }
            return isPushSuccess;
        }
        private async void SaveRLDCActivityStatus(string topicName, bool isSuccess, TRASShortfallKafkaRequestModel ancillaryShortfallKafkaModel, string message)
        {
            const string methodName = "SaveRLDCActivityStatus";
            string logMessage = UtilConstants.METHOD_ENTRY + methodName + "for topic - " + topicName;
            _logger.LogInformation(logMessage);
            try
            {
                //if (topicName == UtilConstants.TOPIC_TRAS_ERLDC_GENERATOR_DATA)
                //{
                //    // Save activity log to Pull History table
                //    TRASGeneratorShortfallPullHistoryActivityModel shortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                //    {
                //        PullStatus = 2,
                //        PullEndTime = DateFunctionalities.GetPrintLogTime(),
                //        DateId = ancillaryShortfallKafkaModel.DateId,
                //        RevisionNo = ancillaryShortfallKafkaModel.RevisionNo,
                //        ER_PullStatus = isSuccess ? true : false,
                //        ER_PullDescription = isSuccess ? "Success" : message,
                //        ER_PullEndTime = DateFunctionalities.GetPrintLogTime(),
                //        TopicName = topicName
                //    };
                //    await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(shortfallData));
                //}
                //else if (topicName == UtilConstants.TOPIC_TRAS_WRLDC_GENERATOR_DATA)
                //{
                //    TRASGeneratorShortfallPullHistoryActivityModel shortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                //    {
                //        PullStatus = 2,
                //        PullEndTime = DateFunctionalities.GetPrintLogTime(),
                //        DateId = ancillaryShortfallKafkaModel.DateId,
                //        RevisionNo = ancillaryShortfallKafkaModel.RevisionNo,
                //        WR_PullStatus = isSuccess ? true : false,
                //        WR_PullDescription = isSuccess ? "Success" : message,
                //        WR_PullEndTime = DateFunctionalities.GetPrintLogTime(),
                //        TopicName = topicName
                //    };
                //    await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(shortfallData));
                //}
                //else if (topicName == UtilConstants.TOPIC_TRAS_NRLDC_GENERATOR_DATA)
                //{
                //    TRASGeneratorShortfallPullHistoryActivityModel shortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                //    {
                //        PullStatus = 2,
                //        PullEndTime = DateFunctionalities.GetPrintLogTime(),
                //        DateId = ancillaryShortfallKafkaModel.DateId,
                //        RevisionNo = ancillaryShortfallKafkaModel.RevisionNo,
                //        NR_PullStatus = isSuccess ? true : false,
                //        NR_PullDescription = isSuccess ? "Success" : message,
                //        NR_PullEndTime = DateFunctionalities.GetPrintLogTime(),
                //        TopicName = topicName
                //    };
                //    await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(shortfallData));
                //}
                //else if (topicName == UtilConstants.TOPIC_TRAS_SRLDC_GENERATOR_DATA)
                //{
                //    TRASGeneratorShortfallPullHistoryActivityModel shortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                //    {
                //        PullStatus = 2,
                //        PullEndTime = DateFunctionalities.GetPrintLogTime(),
                //        DateId = ancillaryShortfallKafkaModel.DateId,
                //        RevisionNo = ancillaryShortfallKafkaModel.RevisionNo,
                //        SR_PullStatus = isSuccess ? true : false,
                //        SR_PullDescription = isSuccess ? "Success" : message,
                //        SR_PullEndTime = DateFunctionalities.GetPrintLogTime(),
                //        TopicName = topicName
                //    };
                //    await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(shortfallData));
                //}
                //else if (topicName == UtilConstants.TOPIC_TRAS_NERLDC_GENERATOR_DATA)
                //{
                //    TRASGeneratorShortfallPullHistoryActivityModel shortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                //    {
                //        PullStatus = 2,
                //        PullEndTime = DateFunctionalities.GetPrintLogTime(),
                //        DateId = ancillaryShortfallKafkaModel.DateId,
                //        RevisionNo = ancillaryShortfallKafkaModel.RevisionNo,
                //        NER_PullStatus = isSuccess ? true : false,
                //        NER_PullDescription = isSuccess ? "Success" : message,
                //        NER_PullEndTime = DateFunctionalities.GetPrintLogTime(),
                //        TopicName = topicName
                //    };
                //    await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(shortfallData));
                //}
                //else 
                if (topicName == UtilConstants.TOPIC_TRAS_CENTRAL_WBES_GENERATOR_DATA)
                {
                    TRASGeneratorShortfallPullHistoryActivityModel shortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                    {
                        PullStatus = 2,
                        PullEndTime = DateFunctionalities.GetPrintLogTime(),
                        DateId = ancillaryShortfallKafkaModel.DateId,
                        TopicName = topicName,
                        WbesRevisionNo = ancillaryShortfallKafkaModel.WbesRevisionNo,
                        WbesSchedulePublishTime = ancillaryShortfallKafkaModel.WbesPublishTime,
                        PullStatusDescription = "Success"
                    };
                    await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(shortfallData));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error in " + methodName + " :: " + ex.StackTrace + " :: " + ex.Message);
                throw ex;
            }
        }
        public async Task PullGeneratorsFlagData(TRASShortfallKafkaRequestModel ancillaryShortfallKafkaModel, string topicName)
        {
            //stop calling NLDC API
            const string methodName = "PullGeneratorsFlagData";
            string logMessage = UtilConstants.METHOD_ENTRY + methodName + "for topic - " + topicName;
            _logger.LogInformation(logMessage);
            await Task.Run(() => _logMonitoringService.SaveAuditLogMonitoring(moduleName, topicName, ancillaryShortfallKafkaModel.ReqId, logMessage, logMessage, ancillaryShortfallKafkaModel.CreatedBy, (int)LogMonitoringSeverity.Success, ancillaryShortfallKafkaModel.ReqId));
            KafkaRequestModel kafkaData;
            string errorMessage = null;
            bool isPushSuccess = false;
            try
            {
                TRASGeneratorShortfallPullHistoryActivityModel shortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                {
                    DateId = ancillaryShortfallKafkaModel.DateId,
                    RevisionNo = ancillaryShortfallKafkaModel.RevisionNo,
                    Generator_PullStartTime = DateFunctionalities.GetPrintLogTime(),
                    TopicName = topicName
                };
                await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(shortfallData));
                // Request monitoring
                kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.Ancillary,
                    (int)KafkaRequestStatus.InProgress, topicName, Guid.Parse(ancillaryShortfallKafkaModel.ReqId), ancillaryShortfallKafkaModel.CreatedBy, ancillaryShortfallKafkaModel.ReqId,
                    ancillaryShortfallKafkaModel, false);
                await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));
                logMessage = methodName + " In progress for topic - " + topicName;
                // Log Monitoring
                await Task.Run(() => _logMonitoringService.SaveAuditLogMonitoring(moduleName, topicName, ancillaryShortfallKafkaModel.ReqId, logMessage, logMessage, ancillaryShortfallKafkaModel.CreatedBy, (int)LogMonitoringSeverity.Success, ancillaryShortfallKafkaModel.ReqId));
                int dateId = ancillaryShortfallKafkaModel.DateId;
                string currDate = dateId.ToString();
                string urlCurrDate = DateFunctionalities.getDateInDashStringFormat(dateId);
                int revisionNo = ancillaryShortfallKafkaModel.RevisionNo;
                string Uri = string.Empty;
                Uri = string.Format(@"https://trasserver.grid-india.in/support/noarAPI?fromDate={0}", urlCurrDate);
                AncillaryShortfallGeneratorFlagPullModels result = new AncillaryShortfallGeneratorFlagPullModels();
                for (int i = 0; i < 2; i++)
                {
                    try
                    {
                        using (var httpClientHandler = new HttpClientHandler())
                        {
                            // Return true to allow certificates that are untrusted/invalid
                            httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => { return true; };
                            using (var _httpClient = new HttpClient(httpClientHandler))
                            {
                                _httpClient.Timeout = TimeSpan.FromSeconds(60);
                                string response = await _httpClient.GetStringAsync(Uri);
                                if (!string.IsNullOrEmpty(response))
                                {
                                    result = JsonConvert.DeserializeObject<AncillaryShortfallGeneratorFlagPullModels>(response);
                                    // Checking if any data present in table, if not insert all 96 blocks
                                    int count = await Task.Run(() => _trasAncillaryRepo.GetGeneratorFlagPullDataCount(dateId));
                                    // Preparing Data from JSON
                                    List<AncillaryShortfallGeneratorFlagPullDataModels> saveDataList = new List<AncillaryShortfallGeneratorFlagPullDataModels>();
                                    foreach (var data in result.Techmin)
                                    {
                                        string[] timeBlockWiseFlag = data.Value.Split(",");
                                        int currTimeBlock = 0;
                                        foreach (string timeBlockValue in timeBlockWiseFlag)
                                        {
                                            currTimeBlock++;
                                            AncillaryShortfallGeneratorFlagPullDataModels saveData = new AncillaryShortfallGeneratorFlagPullDataModels();
                                            saveData.DateID = dateId;
                                            saveData.Acronym = data.Key;
                                            saveData.TimeBlockID = currTimeBlock;
                                            saveData.TechMinSuppRequired = Convert.ToInt32(timeBlockValue);
                                            saveData.IsExcluded = 0;
                                            saveData.IsActive = 1;
                                            saveData.CreatedBy = "SYSTEM ADMIN";
                                            saveDataList.Add(saveData);
                                        }
                                    }
                                    // Exclusion
                                    foreach (var addedData in saveDataList)
                                    {
                                        var matchedData = result.Exclude.Where(a => a.Key == addedData.Acronym).FirstOrDefault();
                                        if (!string.IsNullOrEmpty(matchedData.Key))
                                        {
                                            string[] timeBlockWiseFlag = matchedData.Value.Split(",");
                                            addedData.IsExcluded = Convert.ToInt32(timeBlockWiseFlag[addedData.TimeBlockID - 1]);
                                        }
                                    }
                                    HashSet<string> savedIDs = new HashSet<string>(saveDataList.Select(s => s.Acronym));
                                    var remainingExcluded = result.Exclude.Where(m => !savedIDs.Contains(m.Key));
                                    foreach (var data in remainingExcluded)
                                    {
                                        string[] timeBlockWiseFlag = data.Value.Split(",");
                                        int currTimeBlock = 0;
                                        foreach (string timeBlockValue in timeBlockWiseFlag)
                                        {
                                            currTimeBlock++;
                                            AncillaryShortfallGeneratorFlagPullDataModels saveData = new AncillaryShortfallGeneratorFlagPullDataModels();
                                            saveData.DateID = dateId;
                                            saveData.Acronym = data.Key;
                                            saveData.TimeBlockID = currTimeBlock;
                                            saveData.TechMinSuppRequired = 0;
                                            saveData.IsExcluded = Convert.ToInt32(timeBlockValue);
                                            saveData.IsActive = 1;
                                            saveData.CreatedBy = "SYSTEM ADMIN";
                                            saveDataList.Add(saveData);
                                        }
                                    }
                                    //OpenSupport
                                    foreach (var addedData in saveDataList)
                                    {
                                        var matchedData = result.Opensupport.Where(a => a.Key == addedData.Acronym).FirstOrDefault();
                                        if (!string.IsNullOrEmpty(matchedData.Key))
                                        {
                                            string[] timeBlockWiseFlag = matchedData.Value.Split(",");
                                            addedData.IsOpenSupport = Convert.ToInt32(timeBlockWiseFlag[addedData.TimeBlockID - 1]);
                                        }
                                    }
                                    savedIDs = new HashSet<string>(saveDataList.Select(s => s.Acronym));
                                    var remainingForOpenSupport = result.Opensupport.Where(m => !savedIDs.Contains(m.Key));
                                    foreach (var data in remainingForOpenSupport)
                                    {
                                        string[] timeBlockWiseFlag = data.Value.Split(",");
                                        int currTimeBlock = 0;
                                        foreach (string timeBlockValue in timeBlockWiseFlag)
                                        {
                                            currTimeBlock++;
                                            AncillaryShortfallGeneratorFlagPullDataModels saveData = new AncillaryShortfallGeneratorFlagPullDataModels();
                                            saveData.DateID = dateId;
                                            saveData.Acronym = data.Key;
                                            saveData.TimeBlockID = currTimeBlock;
                                            saveData.TechMinSuppRequired = 0;
                                            saveData.IsExcluded = 0;
                                            saveData.IsOpenSupport = Convert.ToInt32(timeBlockValue);
                                            saveData.IsActive = 1;
                                            saveData.CreatedBy = "SYSTEM ADMIN";
                                            saveDataList.Add(saveData);
                                        }
                                    }

                                    // Checking if any data present in table, if not insert all 96 blocks
                                    if (count == 0)
                                    {
                                        using (TransactionScope ts = ExtensionMethods.getTransactionScopeInstance())
                                        {
                                            await Task.Run(() => _ancillaryRepo.SaveGeneratorFlagPullData(saveDataList));
                                            ts.Complete();
                                        }
                                        using (TransactionScope ts = ExtensionMethods.getTransactionScopeInstance())
                                        {
                                            await Task.Run(() => _ancillaryRepo.UpdateGeneratorDespenseFlagFromPullData(dateId, 1, 96));
                                            ts.Complete();
                                        }
                                    }
                                    else // Checking if any data present in table, if yes insert for blocks greater than equal to current time block
                                    {
                                        List<TimeBlocks> timeBlocks = await _timeblockService.GetAllTimeBlocks();
                                        DateTime currentTime = DateTime.UtcNow.AddMinutes(UtilConstants.UTC_IST_TIME_GAP_MINUTE);
                                        TimeSpan interval = currentTime.Subtract(currentTime.Date);
                                        int intervalTime = interval.Hours * 100 + interval.Minutes;
                                        if (timeBlocks.Exists(x => intervalTime >= x.StartTimeInt && intervalTime <= x.EndTimeInt))
                                        {
                                            int currentTimeBlock = timeBlocks.Where(x => intervalTime >= x.StartTimeInt && intervalTime <= x.EndTimeInt).Select(t => t.Id).FirstOrDefault();
                                            saveDataList.RemoveAll(a => a.TimeBlockID < currentTimeBlock); // Removing data of lesses time blocks from JSON
                                            List<AncillaryShortfallGeneratorFlagPullDataModels> savedDataList = new List<AncillaryShortfallGeneratorFlagPullDataModels>();
                                            List<AncillaryShortfallGeneratorFlagPullDataModels> addDataList = new List<AncillaryShortfallGeneratorFlagPullDataModels>();
                                            List<AncillaryShortfallGeneratorFlagPullDataModels> updateDataList = new List<AncillaryShortfallGeneratorFlagPullDataModels>();
                                            savedDataList = await Task.Run(() => _trasAncillaryRepo.GetGeneratorFlagPullData(dateId, currentTimeBlock, 96));
                                            foreach (var data in saveDataList)
                                            {
                                                if (savedDataList.Where(a => a.Acronym == data.Acronym && a.DateID == data.DateID && a.TimeBlockID == data.TimeBlockID).Count() == 0)
                                                {
                                                    addDataList.Add(data);
                                                }
                                                else if (savedDataList.Where(a => a.Acronym == data.Acronym && a.DateID == data.DateID && a.TimeBlockID == data.TimeBlockID &&
                                                                            (a.TechMinSuppRequired != data.TechMinSuppRequired ||
                                                                            a.IsExcluded != data.IsExcluded ||
                                                                            a.IsOpenSupport != data.IsOpenSupport)).Count() == 1)
                                                {
                                                    data.ID = savedDataList.Where(a => a.Acronym == data.Acronym && a.DateID == data.DateID && a.TimeBlockID == data.TimeBlockID &&
                                                                        (a.TechMinSuppRequired != data.TechMinSuppRequired ||
                                                                        a.IsExcluded != data.IsExcluded ||
                                                                        a.IsOpenSupport != data.IsOpenSupport)).Select(a => a.ID).FirstOrDefault();
                                                    updateDataList.Add(data);
                                                }
                                            }
                                            if (addDataList.Count() > 0)
                                            {
                                                using (TransactionScope ts = ExtensionMethods.getTransactionScopeInstance())
                                                {
                                                    await Task.Run(() => _ancillaryRepo.SaveGeneratorFlagPullData(addDataList));
                                                    ts.Complete();
                                                }
                                            }
                                            if (updateDataList.Count() > 0)
                                            {
                                                using (TransactionScope ts = ExtensionMethods.getTransactionScopeInstance())
                                                {
                                                    await Task.Run(() => _ancillaryRepo.UpdateGeneratorFlagPullDataIsActive(updateDataList));
                                                    await Task.Run(() => _ancillaryRepo.SaveGeneratorFlagPullData(updateDataList));
                                                    ts.Complete();
                                                }
                                            }
                                            using (TransactionScope ts = ExtensionMethods.getTransactionScopeInstance())
                                            {
                                                await Task.Run(() => _ancillaryRepo.UpdateGeneratorDespenseFlagFromPullData(dateId, currentTimeBlock, currentTimeBlock));
                                                ts.Complete();
                                            }
                                        }
                                    }
                                    // Save activity log to Pull History table
                                    TRASGeneratorShortfallPullHistoryActivityModel finshedshortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                                    {
                                        DateId = ancillaryShortfallKafkaModel.DateId,
                                        RevisionNo = ancillaryShortfallKafkaModel.RevisionNo,
                                        Generator_PullStatus = true,
                                        Generator_PullDescription = "Success",
                                        Generator_PullEndTime = DateFunctionalities.GetPrintLogTime(),
                                        TopicName = topicName
                                    };
                                    await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(finshedshortfallData));
                                    //save success into tras despatch exception table and history tables
                                    SaveRLDCActivityStatus(topicName, true, ancillaryShortfallKafkaModel, string.Empty);
                                    TRASGeneralExceptionModel trasException = new TRASGeneralExceptionModel()
                                    {
                                        ExecTime = DateFunctionalities.GetPrintLogTime(),
                                        DateID = dateId,
                                        ExceptionType = $" Generator Flag Pull consumer process {methodName} completed ",
                                        ExceptionMessage = methodName + " - Generator Flag Pull consumer process success ",
                                        ExceptionCategoryID = (int)TrasGeneralExceptionEnum.SHORTFALL_PULL_JOB
                                    };
                                    await _ancillaryActivityLog.SaveTRASGeneralExecptionActivityLog(trasException);
                                    isPushSuccess = true;
                                    break;
                                }
                                else
                                {
                                    // Save activity log to Pull History table
                                    TRASGeneratorShortfallPullHistoryActivityModel finshedshortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                                    {
                                        DateId = ancillaryShortfallKafkaModel.DateId,
                                        RevisionNo = ancillaryShortfallKafkaModel.RevisionNo,
                                        Generator_PullStatus = false,
                                        Generator_PullDescription = $"{methodName} - Generator Flag Pull consumer process failed " + ". Re trial no. - " + (i + 1).ToString(),
                                        Generator_PullEndTime = DateFunctionalities.GetPrintLogTime(),
                                        TopicName = topicName
                                    };
                                    await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(finshedshortfallData));

                                    string exceptionMessage = $"{methodName} - Generator Flag Pull consumer process failed - " + ". Re trial no. - " + (i + 1).ToString() + " - " + Uri;
                                    _logger.LogError(exceptionMessage);
                                    SaveRLDCActivityStatus(topicName, false, ancillaryShortfallKafkaModel, exceptionMessage);
                                    TRASGeneralExceptionModel fetchException = new TRASGeneralExceptionModel()
                                    {
                                        ExecTime = DateFunctionalities.GetPrintLogTime(),
                                        DateID = dateId,
                                        ExceptionType = $"{methodName} - Generator Flag Pull consumer process failed " + ". Re trial no. - " + (i + 1).ToString(),
                                        ExceptionMessage = exceptionMessage,
                                        ExceptionCategoryID = (int)TrasGeneralExceptionEnum.SHORTFALL_PULL_JOB
                                    };
                                    await _ancillaryActivityLog.SaveTRASGeneralExecptionActivityLog(fetchException);
                                    isPushSuccess = false;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {

                        if (ex.InnerException != null)
                        {
                            errorMessage = $"{ex.Message} {ex.InnerException}";
                        }
                        else
                        {
                            errorMessage = ex.Message;
                        }
                        _logger.LogError("There is some problem while fetching data. Please try again in some time." + " Re trial no. - " + (i + 1).ToString() + " - " + Uri + " - " + errorMessage);
                        string exceptionMessage = $"{methodName} - Generator Flag Pull consumer process failed. " + "Re trial no. - " + (i + 1).ToString() + " - " + ex.Message + " - " + Uri;
                        // Save activity log to Pull History table
                        TRASGeneratorShortfallPullHistoryActivityModel finshedshortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                        {
                            DateId = ancillaryShortfallKafkaModel.DateId,
                            RevisionNo = ancillaryShortfallKafkaModel.RevisionNo,
                            Generator_PullStatus = false,
                            Generator_PullDescription = exceptionMessage,
                            Generator_PullEndTime = DateFunctionalities.GetPrintLogTime(),
                            TopicName = topicName
                        };
                        await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(finshedshortfallData));

                        TRASGeneralExceptionModel fetchException = new TRASGeneralExceptionModel()
                        {
                            ExecTime = DateFunctionalities.GetPrintLogTime(),
                            DateID = dateId,
                            ExceptionType = $"{methodName} - Generator Flag Pull consumer process failed " + ". Re trial no. - " + (i + 1).ToString(),
                            ExceptionMessage = exceptionMessage,
                            ExceptionCategoryID = (int)TrasGeneralExceptionEnum.SHORTFALL_PULL_JOB
                        };
                        await _ancillaryActivityLog.SaveTRASGeneralExecptionActivityLog(fetchException);
                        isPushSuccess = false;
                    }
                }
                //Logging to Kafka for shortfall pull completion
                kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.Ancillary,
                   (int)KafkaRequestStatus.Completed, topicName, Guid.Parse(ancillaryShortfallKafkaModel.ReqId), ancillaryShortfallKafkaModel.CreatedBy, ancillaryShortfallKafkaModel.ReqId,
                   ancillaryShortfallKafkaModel, true, (int)KafkaResponseStatus.Successful);
                await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));

                logMessage = UtilConstants.METHOD_EXIT + "  Generator Flag Pull process completed for topic - " + topicName;
                await Task.Run(() => _logMonitoringService.SaveAuditLogMonitoring(moduleName, topicName, ancillaryShortfallKafkaModel.ReqId, logMessage, logMessage, ancillaryShortfallKafkaModel.CreatedBy, (int)LogMonitoringSeverity.Success, ancillaryShortfallKafkaModel.ReqId));
            }
            catch (Exception ex)
            {
                _logger.LogError("Error in " + methodName + " :: " + ex.StackTrace + " :: " + ex.Message);

                kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.Ancillary,
                   (int)KafkaRequestStatus.Completed, topicName, Guid.Parse(ancillaryShortfallKafkaModel.ReqId), ancillaryShortfallKafkaModel.CreatedBy, ancillaryShortfallKafkaModel.ReqId,
                   ancillaryShortfallKafkaModel, true, (int)KafkaResponseStatus.Failed);
                await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));

                logMessage = UtilConstants.METHOD_EXIT + " Generator Flag Pull process failed for topic - " + topicName;
                await Task.Run(() => _logMonitoringService.SaveAuditLogMonitoring(moduleName, topicName, ancillaryShortfallKafkaModel.ReqId, ex.Message, logMessage, ancillaryShortfallKafkaModel.CreatedBy, (int)LogMonitoringSeverity.Failure, ancillaryShortfallKafkaModel.ReqId));
                // Save activity log to Pull History table
                TRASGeneratorShortfallPullHistoryActivityModel finshedshortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                {
                    DateId = ancillaryShortfallKafkaModel.DateId,
                    RevisionNo = ancillaryShortfallKafkaModel.RevisionNo,
                    Generator_PullStatus = false,
                    Generator_PullDescription = methodName + " - consumer process failed " + " - " + ex.Message,
                    Generator_PullEndTime = DateFunctionalities.GetPrintLogTime(),
                    TopicName = topicName
                };
                await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(finshedshortfallData));
                //save into tras despatch exception table
                TRASGeneralExceptionModel trasException = new TRASGeneralExceptionModel()
                {
                    ExecTime = DateFunctionalities.GetPrintLogTime(),
                    DateID = ancillaryShortfallKafkaModel.DateId,
                    ExceptionType = $" Generator Flag Pull {methodName} failed ",
                    ExceptionMessage = methodName + " - consumer process failed " + " - " + ex.Message,
                    ExceptionCategoryID = (int)TrasGeneralExceptionEnum.SHORTFALL_PULL_JOB
                };
                await _ancillaryActivityLog.SaveTRASGeneralExecptionActivityLog(trasException);
            }
            //return isPushSuccess;
        }

        public async Task SaveTRASIntraStateData(TRASShortfallKafkaRequestModel ancillaryShortfallKafkaModel, string topicName)
        {
            //Shortfall Dashboard
            const string methodName = "SaveTRASIntraStateData";
            string logMessage = UtilConstants.METHOD_ENTRY + methodName + "for topic - " + topicName;
            _logger.LogInformation(logMessage);
            await Task.Run(() => _logMonitoringService.SaveAuditLogMonitoring(moduleName, topicName, ancillaryShortfallKafkaModel.ReqId, logMessage, logMessage, "", (int)LogMonitoringSeverity.Success, ancillaryShortfallKafkaModel.ReqId));
            KafkaRequestModel kafkaData;
            try
            {
                // Request monitoring
                kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.Ancillary,
                    (int)KafkaRequestStatus.InProgress, topicName, Guid.Parse(ancillaryShortfallKafkaModel.ReqId), "", ancillaryShortfallKafkaModel.ReqId,
                    ancillaryShortfallKafkaModel, false);
                await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));
                logMessage = methodName + " In progress for topic - " + topicName;
                // Log Monitoring
                await Task.Run(() => _logMonitoringService.SaveAuditLogMonitoring(moduleName, topicName, ancillaryShortfallKafkaModel.ReqId, logMessage, logMessage, "", (int)LogMonitoringSeverity.Success, ancillaryShortfallKafkaModel.ReqId));

                List<URLDetails> urlDetailsList = new List<URLDetails>();
                URLDetails urlDetails = new URLDetails();

                if (topicName == UtilConstants.TOPIC_TRAS_INTRA_STATE_NLDC_GENERATOR_DATA)
                {
                    urlDetails.UserName = "NA";
                    urlDetails.Password = "NA";
                    urlDetails.RegionId = -1;
                    TRASGeneratorShortfallPullHistoryActivityModel shortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                    {
                        PullStatus = 1, // do not make to 1 if already 1
                        DateId = ancillaryShortfallKafkaModel.DateId,
                        RevisionNo = ancillaryShortfallKafkaModel.RevisionNo,
                        ER_PullStartTime = DateFunctionalities.GetPrintLogTime(),
                        TopicName = topicName
                    };
                    await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(shortfallData, ancillaryShortfallKafkaModel.CurrentDatePullId));

                    if (ancillaryShortfallKafkaModel.TimeBlockID == 95 || ancillaryShortfallKafkaModel.TimeBlockID == 96)
                    {
                        int nextDayDateId = 0;
                        DateTime nextDayDate = DateFunctionalities.getDateInDateFormat(ancillaryShortfallKafkaModel.DateId, 0).AddDays(1);
                        nextDayDateId = DateFunctionalities.getDateInNumberFormat(nextDayDate);

                        TRASGeneratorShortfallPullHistoryActivityModel nextDateShortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                        {
                            PullStatus = 1, // do not make to 1 if already 1
                            DateId = nextDayDateId,
                            RevisionNo = ancillaryShortfallKafkaModel.RevisionNo,
                            ER_PullStartTime = DateFunctionalities.GetPrintLogTime(),
                            TopicName = topicName
                        };
                        await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(nextDateShortfallData, ancillaryShortfallKafkaModel.NextDatePullId));
                    }
                }

                bool isPullSuccess = false;
                if (topicName == UtilConstants.TOPIC_TRAS_INTRA_STATE_NLDC_GENERATOR_DATA)
                {
                    isPullSuccess = await Task.Run(() => FetchAndSaveIntraStateGeneratorData(urlDetails, topicName, ancillaryShortfallKafkaModel));
                }
                else
                {
                    //To-Do call WBES Centralized API and save data
                    //isPullSuccess = await Task.Run(() => FetchAndSaveAncillaryGeneratorData(urlDetails, topicName, ancillaryShortfallKafkaModel, true));
                }
                //TRASGeneratorShortfallPullHistoryActivityModel finalShortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                //{
                //    PullStatus = 2,
                //    DateId = ancillaryShortfallKafkaModel.DateId,
                //    RevisionNo = ancillaryShortfallKafkaModel.RevisionNo,
                //    PullEndTime = DateFunctionalities.GetPrintLogTime(),
                //    PullStatusDescription = isPullSuccess ? "Success" : "Failed",
                //    TopicName = UtilConstants.TOPIC_TRAS_INTRA_STATE_NLDC_GENERATOR_DATA,
                //    //WbesRevisionNo = ancillaryShortfallKafkaModel.WbesRevisionNo,
                //    WbesSchedulePublishTime = ancillaryShortfallKafkaModel.WbesPublishTime
                //};
                //await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(finalShortfallData));

                //if I know this is TB 95 and 96, then I can insert one row in log history


            }
            catch (Exception e)
            {
                kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.Ancillary,
                  (int)KafkaRequestStatus.Completed, topicName, Guid.Parse(ancillaryShortfallKafkaModel.ReqId), "", ancillaryShortfallKafkaModel.ReqId,
                  ancillaryShortfallKafkaModel, true, (int)KafkaResponseStatus.Failed, e.Message);
                await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));
                await Task.Run(() => _logMonitoringService.SaveAuditLogMonitoring(moduleName, topicName, ancillaryShortfallKafkaModel.ReqId, e.Message, e.StackTrace, "", (int)LogMonitoringSeverity.Failure, ancillaryShortfallKafkaModel.ReqId));
            }
        }

        private async Task<bool> FetchAndSaveIntraStateGeneratorData(URLDetails urlDetail, string topicName, TRASShortfallKafkaRequestModel ancillaryShortfallKafkaModel)
        {
            const string methodName = "FetchAndSaveIntraStateGeneratorData";
            string logMessage = UtilConstants.METHOD_ENTRY + methodName + "for topic - " + topicName;
            _logger.LogInformation(logMessage);
            await Task.Run(() => _logMonitoringService.SaveAuditLogMonitoring(moduleName, topicName, ancillaryShortfallKafkaModel.ReqId, logMessage, logMessage, ancillaryShortfallKafkaModel.CreatedBy, (int)LogMonitoringSeverity.Success, ancillaryShortfallKafkaModel.ReqId));
            KafkaRequestModel kafkaData;
            string errorMessage = null;
            bool isPushSuccess = false;
            //string wbesPullEnabled = string.Empty;
            try
            {
                //wbesPullEnabled = await Task.Run(() => _configValueRepo.GetConfigValueByKey("TRAS_WBES_PULL"));
                //if (!string.IsNullOrEmpty(wbesPullEnabled) && wbesPullEnabled.ToLower() == "yes")
                if (true)
                {
                    // Request monitoring
                    kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.Ancillary,
                    (int)KafkaRequestStatus.InProgress, topicName, Guid.Parse(ancillaryShortfallKafkaModel.ReqId), ancillaryShortfallKafkaModel.CreatedBy, ancillaryShortfallKafkaModel.ReqId,
                    ancillaryShortfallKafkaModel, false);
                    await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));
                    logMessage = methodName + " In progress for topic - " + topicName;
                    // Log Monitoring
                    await Task.Run(() => _logMonitoringService.SaveAuditLogMonitoring(moduleName, topicName, ancillaryShortfallKafkaModel.ReqId, logMessage, logMessage, ancillaryShortfallKafkaModel.CreatedBy, (int)LogMonitoringSeverity.Success, ancillaryShortfallKafkaModel.ReqId));
                    int dateId = ancillaryShortfallKafkaModel.DateId;

                    int revisionNo = ancillaryShortfallKafkaModel.RevisionNo;
                    string regionURL = _wbesEndPointService.getWBESRldcGeneratorAPIsURL(urlDetail.RegionId);
                    string Uri = string.Empty;

                    //Current Time block Finding
                    List<TimeBlocks> timeBlocks = await _timeblockService.GetAllTimeBlocks();
                    DateTime currentTime = DateTime.UtcNow.AddMinutes(UtilConstants.UTC_IST_TIME_GAP_MINUTE);
                    TimeSpan interval = currentTime.Subtract(currentTime.Date);
                    int intervalTime = interval.Hours * 100 + interval.Minutes;
                    if (timeBlocks.Exists(x => intervalTime >= x.StartTimeInt && intervalTime <= x.EndTimeInt))
                    {
                        int currentTimeBlock = timeBlocks.Where(x => intervalTime >= x.StartTimeInt && intervalTime <= x.EndTimeInt).Select(t => t.Id).FirstOrDefault();
                        int loopCount = 1;
                        for (int x = 0; x < loopCount; x++)
                        {
                            string currDate = dateId.ToString();
                            string urlCurrDate = DateFunctionalities.getDateInDashStringFormat(dateId);
                            List<EmergencyGeneratorScheduleRepoModel> emergencyScheduleDataList = new List<EmergencyGeneratorScheduleRepoModel>();
                            TRASIntraStateGeneratorPullModel intraStateGeneratorPullData = new TRASIntraStateGeneratorPullModel();

                            //int wbesPrevRevNo = await Task.Run(() => _infraIAncillaryRepo.GetPrevFullSchdRevisionNo(dateId));

                            try
                            {

                                string intraStateData = await _ancillaryWbesApiService.GetIntrastatedata(dateId);
                                try
                                {
                                    if (!string.IsNullOrEmpty(intraStateData) && intraStateData != "NO DATA")
                                    {

                                        var data = JsonConvert.DeserializeObject<TRASIntraStateGeneratorPullModel>(intraStateData);
                                        intraStateGeneratorPullData = data;

                                        int wbesRevisionNo = 0;

                                        intraStateGeneratorPullData = data;
                                        List<decimal> calculatedDCList = new List<decimal>();
                                        decimal rampUpData = 0;
                                        decimal rampDownData = 0;

                                        List<decimal> rampUpList = new List<decimal>();
                                        List<decimal> rampDownList = new List<decimal>();

                                        if (intraStateGeneratorPullData != null)
                                        {
                                            string wbesSchedulePublishedTime = intraStateGeneratorPullData.currentIST;
                                            ancillaryShortfallKafkaModel.WbesPublishTime = wbesSchedulePublishedTime;
                                            if (intraStateGeneratorPullData.data != null && intraStateGeneratorPullData.data.Count > 0)
                                            {
                                                //START
                                                foreach (GeneratorData scheduleData in intraStateGeneratorPullData.data)
                                                {
                                                    List<decimal> netScheduleList = new List<decimal>();
                                                    if (scheduleData != null && scheduleData.genname.ToUpper() != "NTPCFDBGPS")
                                                    {
                                                        EmergencyGeneratorScheduleRepoModel emergencyScheduleDataModel = new EmergencyGeneratorScheduleRepoModel();
                                                        for (int i = 0; i < 96; i++)
                                                        {
                                                            decimal net = 0;
                                                            net = Math.Abs(Math.Abs(scheduleData.sch[i]) + (Math.Abs(scheduleData.scucup[i]) - Math.Abs(scheduleData.scucdn[i]))) * -1;
                                                            netScheduleList.Add(net);
                                                        }
                                                        emergencyScheduleDataModel.RampUp = scheduleData.rampup;
                                                        emergencyScheduleDataModel.RampDown = scheduleData.rampdn;
                                                        emergencyScheduleDataModel.TechMin = scheduleData.pmin;
                                                        emergencyScheduleDataModel.DC = scheduleData.pmax;
                                                        emergencyScheduleDataModel.ACRONYM = scheduleData.genname;
                                                        emergencyScheduleDataModel.NetSchedule = netScheduleList;
                                                        emergencyScheduleDataModel.IS_INTRA_STATE = 1;
                                                        emergencyScheduleDataModel.TECH_MIN_PERCENT = Enumerable.Repeat(50m, 96).ToList();
                                                        emergencyScheduleDataList.Add(emergencyScheduleDataModel);
                                                    }

                                                    if (scheduleData != null && scheduleData.genname.ToUpper() == "NTPCFDBGPS")
                                                    {
                                                        EmergencyGeneratorScheduleRepoModel emergencyScheduleDataModel = new EmergencyGeneratorScheduleRepoModel();
                                                        emergencyScheduleDataModel.TechMin = scheduleData.pmin;
                                                        for (int i = 0; i < 96; i++)
                                                        {
                                                            //if (scheduleData.pmaxOC[i] + scheduleData.pmaxCC[i] == 0)
                                                            //{
                                                            //    rampUpData = 0;
                                                            //    rampDownData = 0;
                                                            //}
                                                            //else
                                                            //{
                                                            //    rampUpData = Math.Round(((scheduleData.rampup[i])
                                                            //   * (scheduleData.pmaxCC[i]) + (scheduleData.rampup[i] * scheduleData.pmaxOC[i]))
                                                            //   / (scheduleData.pmaxCC[i] + scheduleData.pmaxOC[i]), 2);

                                                            //    rampDownData = Math.Round(((scheduleData.rampdn[i])
                                                            //   * (scheduleData.pmaxCC[i]) + (scheduleData.rampdn[i] * scheduleData.pmaxOC[i]))
                                                            //   / (scheduleData.pmaxCC[i] + scheduleData.pmaxOC[i]), 2);

                                                            //}
                                                            decimal net = 0;
                                                            net = Math.Abs(Math.Abs(scheduleData.sch[i]) + (Math.Abs(scheduleData.scucup[i]) - Math.Abs(scheduleData.scucdn[i]))) * -1;
                                                            netScheduleList.Add(net);

                                                            //rampUpList.Add(rampUpData);
                                                            //rampDownList.Add(rampDownData);
                                                            decimal DCData = scheduleData.pmaxOC[i] + scheduleData.pmaxCC[i];
                                                            calculatedDCList.Add(DCData);
                                                        }
                                                        emergencyScheduleDataModel.RampUp = scheduleData.rampup;
                                                        emergencyScheduleDataModel.RampDown = scheduleData.rampdn;
                                                        emergencyScheduleDataModel.DC = calculatedDCList;
                                                        emergencyScheduleDataModel.ACRONYM = scheduleData.genname;
                                                        emergencyScheduleDataModel.NetSchedule = netScheduleList;
                                                        emergencyScheduleDataModel.IS_INTRA_STATE = 1;
                                                        emergencyScheduleDataModel.TECH_MIN_PERCENT = Enumerable.Repeat(55m, 96).ToList();
                                                        emergencyScheduleDataModel.SCEDOnbarCCAmount = scheduleData.pmaxCC;
                                                        emergencyScheduleDataModel.SCEDOnbarOCAmount = scheduleData.pmaxOC;
                                                        emergencyScheduleDataList.Add(emergencyScheduleDataModel);
                                                    }
                                                }
                                                //END

                                            }
                                        }
                                    }

                                }
                                catch (Exception ex)
                                {
                                    _logger.LogError(methodName + " NLDC Intra State Generator Pull - " + " Error - " + ex.Message + " - " + ex.StackTrace);
                                    //throw new Exception(methodName + " Error - " + ex.Message + " - " + ex.StackTrace);
                                }



                                //section-abcd after http-get response additional code start
                                using (TransactionScope ts = ExtensionMethods.getTransactionScopeInstance())
                                {
                                    int newRevNo = revisionNo;

                                    Dictionary<int, int> parentDataList = new Dictionary<int, int>();
                                    //for (int j = 1; j <= 5; j++)
                                    //{
                                    //    await Task.Run(() => _ancillaryRepo.DeleteAncillaryShortfallData(j, currDate));
                                    //    int trasRLDCGeneratorMasterId = await Task.Run(() => _ancillaryRepo.SaveAncillaryShortfallMasterData(result, j, 1, newRevNo));
                                    //    parentDataList.Add(j, trasRLDCGeneratorMasterId);
                                    //}

                                    if (emergencyScheduleDataList.Count > 0)
                                    {
                                        await Task.Run(() => _ancillaryRepo.DeleteIntraStateData(currDate));
                                        int trasRLDCGeneratorMasterId = await Task.Run(() => _ancillaryRepo.SaveIntraStateMasterData(intraStateGeneratorPullData, newRevNo, dateId));
                                        parentDataList.Add(-1, trasRLDCGeneratorMasterId);


                                        //List<TRASwbesNoarMappingModel> mappingDataList = await Task.Run(() => _infraIAncillaryRepo.GetAllNoarWbesMappingList());
                                        //await Task.Run(() => _ancillaryRepo.SaveCentralizedGeneratorScheduleData(result.sellerWiseDetailsList, parentDataList, mappingDataList));
                                        await Task.Run(() => _ancillaryRepo.SaveIntraStateDetailData(emergencyScheduleDataList, parentDataList));
                                    }

                                    ts.Complete();
                                }


                                //save success into tras despatch exception table and history tables
                                SaveRLDCActivityStatus(topicName, true, ancillaryShortfallKafkaModel, string.Empty);
                                TRASGeneralExceptionModel trasException = new TRASGeneralExceptionModel()
                                {
                                    ExecTime = DateFunctionalities.GetPrintLogTime(),
                                    DateID = dateId,
                                    ExceptionType = methodName + " completed",
                                    ExceptionMessage = "NLDC Intra State Schedule Pull Successfull",
                                    ExceptionCategoryID = (int)TrasGeneralExceptionEnum.INTRA_STATE_DATA_PULL_JOB
                                };
                                await _ancillaryActivityLog.SaveTRASGeneralExecptionActivityLog(trasException);
                                isPushSuccess = true;

                                //if full schd rev no is the same as prev full schd rev no send email & sms alert
                                //if (wbesPrevRevNo == generatorScheduleResult.FullSchdRevisionNo)
                                //{
                                //    await Task.Run(() => _ancillaryService.SameRevNoNotification(wbesPrevRevNo, currentTimeBlock, dateId));
                                //}

                                //section-abcd after http-get response additional code end
                            }
                            catch (Exception ex)
                            {

                                if (ex.InnerException != null)
                                {
                                    errorMessage = $"{ex.Message} {ex.InnerException}";
                                }
                                else
                                {
                                    errorMessage = ex.Message;
                                }

                                _logger.LogError("There is some problem while fetching data from WBES. Please try again in some time. - " + errorMessage);
                                string exceptionMessage = $"{methodName} - process failed. - " + ex.Message + " - " + Uri;
                                SaveRLDCActivityStatus(topicName, false, ancillaryShortfallKafkaModel, exceptionMessage);
                                TRASGeneralExceptionModel fetchException = new TRASGeneralExceptionModel()
                                {
                                    ExecTime = DateFunctionalities.GetPrintLogTime(),
                                    DateID = dateId,
                                    ExceptionType = $"{methodName} process failed. ",
                                    ExceptionMessage = exceptionMessage,
                                    ExceptionCategoryID = (int)TrasGeneralExceptionEnum.INTRA_STATE_DATA_PULL_JOB
                                };
                                await _ancillaryActivityLog.SaveTRASGeneralExecptionActivityLog(fetchException);
                                isPushSuccess = false;
                            }

                            TRASGeneratorShortfallPullHistoryActivityModel finalShortfallData = new TRASGeneratorShortfallPullHistoryActivityModel()
                            {
                                PullStatus = 2,
                                DateId = dateId,
                                RevisionNo = ancillaryShortfallKafkaModel.RevisionNo,
                                PullEndTime = DateFunctionalities.GetPrintLogTime(),
                                PullStatusDescription = isPushSuccess ? "Intra State Pull Success" : "Intra State Pull Failed",
                                TopicName = UtilConstants.TOPIC_TRAS_INTRA_STATE_NLDC_GENERATOR_DATA,
                                //WbesRevisionNo = ancillaryShortfallKafkaModel.WbesRevisionNo,
                                WbesSchedulePublishTime = ancillaryShortfallKafkaModel.WbesPublishTime
                            };
                            await Task.Run(() => _trasAncillaryRepo.UpsertTrasGeneratorShortfallDataPullActivity(finalShortfallData, x == 0 ? ancillaryShortfallKafkaModel.CurrentDatePullId : ancillaryShortfallKafkaModel.NextDatePullId));


                            //loop again for next date                            
                            if ((currentTimeBlock == 95 || currentTimeBlock == 96) && loopCount == 1)
                            {
                                DateTime nextDayDate = DateFunctionalities.getDateInDateFormat(dateId, 0).AddDays(1);
                                dateId = DateFunctionalities.getDateInNumberFormat(nextDayDate);
                                loopCount = 2;
                            }


                        }

                        //Logging to Kafka for shortfall pull completion
                        kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.Ancillary,
                           (int)KafkaRequestStatus.Completed, topicName, Guid.Parse(ancillaryShortfallKafkaModel.ReqId), ancillaryShortfallKafkaModel.CreatedBy, ancillaryShortfallKafkaModel.ReqId,
                           ancillaryShortfallKafkaModel, true, (int)KafkaResponseStatus.Successful);
                        await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));

                        logMessage = UtilConstants.METHOD_EXIT + "  wbes api pull process completed for topic - " + topicName;
                        await Task.Run(() => _logMonitoringService.SaveAuditLogMonitoring(moduleName, topicName, ancillaryShortfallKafkaModel.ReqId, logMessage, logMessage, ancillaryShortfallKafkaModel.CreatedBy, (int)LogMonitoringSeverity.Success, ancillaryShortfallKafkaModel.ReqId));

                        //Logging to Kafka for shortfall config UPSERT Start
                        kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.Ancillary,
                           (int)KafkaRequestStatus.Completed, topicName, Guid.Parse(ancillaryShortfallKafkaModel.ReqId), ancillaryShortfallKafkaModel.CreatedBy, ancillaryShortfallKafkaModel.ReqId,
                           ancillaryShortfallKafkaModel, true, (int)KafkaResponseStatus.Successful);
                        await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));

                        logMessage = UtilConstants.METHOD_EXIT + " Shortfall Data Config value Upsert Started for topic - " + topicName;
                        await Task.Run(() => _logMonitoringService.SaveAuditLogMonitoring(moduleName, topicName, ancillaryShortfallKafkaModel.ReqId, logMessage, logMessage, ancillaryShortfallKafkaModel.CreatedBy, (int)LogMonitoringSeverity.Success, ancillaryShortfallKafkaModel.ReqId));

                        _logger.LogError("Shortfall Data Config value Upsert Started for topic - " + topicName);
                        try
                        {
                            // INSERT / UPDATE DATA INTO SHORTFALL DATA CINFIG TABLE
                            using (TransactionScope ts = ExtensionMethods.getTransactionScopeInstance())
                            {
                                ts.Complete();

                                //Logging to Kafka for shortfall config UPSERT End
                                _logger.LogError("Shortfall Data Config value Upsert Ended for topic - " + topicName);
                                kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.Ancillary,
                                (int)KafkaRequestStatus.Completed, topicName, Guid.Parse(ancillaryShortfallKafkaModel.ReqId), ancillaryShortfallKafkaModel.CreatedBy, ancillaryShortfallKafkaModel.ReqId,
                                ancillaryShortfallKafkaModel, true, (int)KafkaResponseStatus.Successful);
                                await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));

                                logMessage = UtilConstants.METHOD_EXIT + " Shortfall Data Config value Upsert Ended for topic - " + topicName;
                                await Task.Run(() => _logMonitoringService.SaveAuditLogMonitoring(moduleName, topicName, ancillaryShortfallKafkaModel.ReqId, logMessage, logMessage, ancillaryShortfallKafkaModel.CreatedBy, (int)LogMonitoringSeverity.Success, ancillaryShortfallKafkaModel.ReqId));
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError("Error in Shortfall Data Config value Upsert for topic - " + topicName);
                            _logger.LogError("Error in " + methodName + " :: " + ex.StackTrace + " :: " + ex.Message);

                            //Logging to Kafka for shortfall config UPSERT Failure
                            kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.Ancillary,
                           (int)KafkaRequestStatus.Completed, topicName, Guid.Parse(ancillaryShortfallKafkaModel.ReqId), ancillaryShortfallKafkaModel.CreatedBy, ancillaryShortfallKafkaModel.ReqId,
                           ancillaryShortfallKafkaModel, true, (int)KafkaResponseStatus.Failed);
                            await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));

                            logMessage = UtilConstants.METHOD_EXIT + " Shortfall Data Config failed for topic - " + topicName;
                            await Task.Run(() => _logMonitoringService.SaveAuditLogMonitoring(moduleName, topicName, ancillaryShortfallKafkaModel.ReqId, ex.Message, logMessage, ancillaryShortfallKafkaModel.CreatedBy, (int)LogMonitoringSeverity.Failure, ancillaryShortfallKafkaModel.ReqId));

                            //save into tras despatch exception table
                            TRASGeneralExceptionModel trasException = new TRASGeneralExceptionModel()
                            {
                                ExecTime = DateFunctionalities.GetPrintLogTime(),
                                DateID = ancillaryShortfallKafkaModel.DateId,
                                ExceptionType = methodName + " process failed.",
                                ExceptionMessage = "Error Details" + " - " + ex.Message,
                                ExceptionCategoryID = (int)TrasGeneralExceptionEnum.INTRA_STATE_DATA_PULL_JOB
                            };
                            await _ancillaryActivityLog.SaveTRASGeneralExecptionActivityLog(trasException);
                        }
                        //END
                    }
                }
                else
                {
                    throw new Exception("WBES Pull is not enabled. Please contact system admin.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error in " + methodName + " :: " + ex.StackTrace + " :: " + ex.Message);

                kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.Ancillary,
                   (int)KafkaRequestStatus.Completed, topicName, Guid.Parse(ancillaryShortfallKafkaModel.ReqId), ancillaryShortfallKafkaModel.CreatedBy, ancillaryShortfallKafkaModel.ReqId,
                   ancillaryShortfallKafkaModel, true, (int)KafkaResponseStatus.Failed);
                await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));

                logMessage = UtilConstants.METHOD_EXIT + " shortfall pull process failed for topic - " + topicName;
                await Task.Run(() => _logMonitoringService.SaveAuditLogMonitoring(moduleName, topicName, ancillaryShortfallKafkaModel.ReqId, ex.Message, logMessage, ancillaryShortfallKafkaModel.CreatedBy, (int)LogMonitoringSeverity.Failure, ancillaryShortfallKafkaModel.ReqId));

                //save into tras despatch exception table
                TRASGeneralExceptionModel trasException = new TRASGeneralExceptionModel()
                {
                    ExecTime = DateFunctionalities.GetPrintLogTime(),
                    DateID = ancillaryShortfallKafkaModel.DateId,
                    ExceptionType = methodName + " process failed.",
                    ExceptionMessage = "Error Details" + " - " + ex.Message,
                    ExceptionCategoryID = (int)TrasGeneralExceptionEnum.INTRA_STATE_DATA_PULL_JOB
                };
                await _ancillaryActivityLog.SaveTRASGeneralExecptionActivityLog(trasException);
            }
            return isPushSuccess;
        }

        public async Task SaveAncillaryATCDataKafkaConsumerService(TRASShortfallKafkaRequestModel ancillaryShortfallKafkaModel, string topicName)
        {
            //Shortfall Dashboard
            const string methodName = "SaveAncillaryATCDataKafkaConsumerService";
            string logMessage = UtilConstants.METHOD_ENTRY + methodName + "for topic - " + topicName;
            _logger.LogInformation(logMessage);
            await Task.Run(() => _logMonitoringService.SaveAuditLogMonitoring(moduleName, topicName, ancillaryShortfallKafkaModel.ReqId, logMessage, logMessage, "", (int)LogMonitoringSeverity.Success, ancillaryShortfallKafkaModel.ReqId));
            KafkaRequestModel kafkaData;
            WBESIntegrationModel integrationDetails = new WBESIntegrationModel();
            TRAS_ATC_MARGIN_MODEL atcMarginTRAS = new TRAS_ATC_MARGIN_MODEL();
            List<TRASATCMarginDataModel> atcMargin = new List<TRASATCMarginDataModel>();
            string currentRLDCName = "CENTRAL-WBES";
            string wbesPullStartTime = string.Empty;
            string wbesPullEndTime = string.Empty;
            string wbesPullStartTimeNext = string.Empty;
            string wbesPullEndTimeNext = string.Empty;
            string wbesScheduledPublisedhOn = string.Empty;
            int wbesRevisionNo = 0;
            int wbesPullAttemptCount = 0;
            int is_latest = 0;
            string wbesPublishTimeString = string.Empty;
            int wbesATCPullwbesATCPullCount = 0;

            try
            {
                // Request monitoring
                kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.Ancillary,
                    (int)KafkaRequestStatus.InProgress, topicName, Guid.Parse(ancillaryShortfallKafkaModel.ReqId), "", ancillaryShortfallKafkaModel.ReqId,
                    ancillaryShortfallKafkaModel, false);
                await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));
                logMessage = methodName + " In progress for topic - " + topicName;
                // Log Monitoring
                await Task.Run(() => _logMonitoringService.SaveAuditLogMonitoring(moduleName, topicName, ancillaryShortfallKafkaModel.ReqId, logMessage, logMessage, "", (int)LogMonitoringSeverity.Success, ancillaryShortfallKafkaModel.ReqId));

                //pull activity
                #region in progess update
                if (topicName == UtilConstants.TOPIC_TRAS_WBES_ATC_DATA)
                {
                    TRASWbesAtcPullHistoryActivityModel shortfallData = new TRASWbesAtcPullHistoryActivityModel()
                    {
                        PullStatus = 1,
                        DateId = ancillaryShortfallKafkaModel.DateId,
                        PullEndTime = DateFunctionalities.GetPrintLogTime()
                    };
                    await Task.Run(() => _trasAncillaryRepo.UpsertTrasWbesAtcDataPullActivity(shortfallData, ancillaryShortfallKafkaModel.CurrentDatePullId));

                    if (ancillaryShortfallKafkaModel.TimeBlockID == 93 || ancillaryShortfallKafkaModel.TimeBlockID == 94 || ancillaryShortfallKafkaModel.TimeBlockID == 95 || ancillaryShortfallKafkaModel.TimeBlockID == 96)
                    {
                        int nextDayDateId = 0;
                        DateTime nextDayDate = DateFunctionalities.getDateInDateFormat(ancillaryShortfallKafkaModel.DateId, 0).AddDays(1);
                        nextDayDateId = DateFunctionalities.getDateInNumberFormat(nextDayDate);

                        TRASWbesAtcPullHistoryActivityModel nextDateShortfallData = new TRASWbesAtcPullHistoryActivityModel()
                        {
                            PullStatus = 1, 
                            DateId = ancillaryShortfallKafkaModel.DateId,
                            PullEndTime = DateFunctionalities.GetPrintLogTime()
                        };
                        await Task.Run(() => _trasAncillaryRepo.UpsertTrasWbesAtcDataPullActivity(nextDateShortfallData, ancillaryShortfallKafkaModel.NextDatePullId));
                    }
                }
                #endregion


                #region data processing
                //wbesATCPullCount
                //int wbesATCPullwbesATCPullCount = await Task.Run(() => _trasAncillaryRepo.GetTRASWbesATCDataPullCount(dateId,currentTimeBlock));

                if (ancillaryShortfallKafkaModel.TimeBlockID == 93 || ancillaryShortfallKafkaModel.TimeBlockID == 94 || ancillaryShortfallKafkaModel.TimeBlockID == 95 || ancillaryShortfallKafkaModel.TimeBlockID == 96)
                {                    
                    var filteredPathNames = new List<string>
                    {
                        "ER_IMPORT","ER_EXPORT","NER_IMPORT","NER_EXPORT","NR_IMPORT",
                        "NR_EXPORT","SR_IMPORT","SR_EXPORT","WR_IMPORT","WR_EXPORT"
                    };

                    integrationDetails.ApiURL = _wbesPullGNASchedule.BaseUrl;
                    integrationDetails.ApiKey = _wbesPullGNASchedule.ApiKey;
                    integrationDetails.UserName = _wbesPullGNASchedule.UserName;
                    integrationDetails.Password = _wbesPullGNASchedule.Password;

                    DateTime nextDayDate = DateFunctionalities.getDateInDateFormat(ancillaryShortfallKafkaModel.DateId, 0).AddDays(1);
                    int nextDayDateId = DateFunctionalities.getDateInNumberFormat(nextDayDate);

                    for (int loopCount = 0; loopCount < 2; loopCount++)
                    {
                        int wbesATCPullwbesATCPullCount95 = 0;
                        bool isPrevWbesVersionReceived = false;
                        int is_latest_2 = 0;
                        bool isSuccess = false;
                        string status = "NO DATA";
                        int dateId = loopCount == 0 ? ancillaryShortfallKafkaModel.DateId : nextDayDateId;                      
                        integrationDetails.Date = DateFunctionalities.getDateInDashStringFormat(dateId);

                        //WBES pull count
                        wbesATCPullwbesATCPullCount95 = await Task.Run(() => _trasAncillaryRepo.GetTRASWbesATCDataPullCount(dateId, ancillaryShortfallKafkaModel.TimeBlockID));

                        //fetching the WBES data
                        if (loopCount == 0)
                        {
                            wbesPullStartTime = DateFunctionalities.GetPrintLogTime();                            
                        }
                        else
                        {
                            wbesPullStartTimeNext = DateFunctionalities.GetPrintLogTime();
                        }                         
                        (atcMarginTRAS, wbesPullAttemptCount, status) = await _ancillaryWbesApiService.FetchWbesTRASATCExternalSchedulData(integrationDetails, ancillaryShortfallKafkaModel.DateId);
                        if (loopCount == 0)
                        {
                            wbesPullEndTime = DateFunctionalities.GetPrintLogTime();
                        }
                        else
                        {
                            wbesPullEndTimeNext = DateFunctionalities.GetPrintLogTime();
                        }                        

                        if (loopCount == 0) //first loop
                        {
                            if (atcMarginTRAS != null && status != "NO DATA")
                            {

                                atcMarginTRAS.LinkPathWiseDataList = atcMarginTRAS.LinkPathWiseDataList
                                .Where(x => x.PathName != null && filteredPathNames.Contains(x.PathName.ToUpper()))
                                .ToList();

                                wbesScheduledPublisedhOn = atcMarginTRAS.CreatedOn.ToString();
                                wbesRevisionNo = atcMarginTRAS.RevisionNo;


                                //same revision filter
                                int prevWbesRevNo = await Task.Run(() => _trasAncillaryRepo.GetTRASATCPullActiveWbesRevision(ancillaryShortfallKafkaModel.DateId));

                                if (!ancillaryShortfallKafkaModel.Is_Manual)
                                {
                                    if (prevWbesRevNo == wbesRevisionNo)
                                    {
                                        isPrevWbesVersionReceived = true;
                                    }
                                }

                                if (!isPrevWbesVersionReceived)
                                {
                                    atcMargin = getTRASAtcMarginMapping(atcMarginTRAS, ancillaryShortfallKafkaModel.CurrentDatePullId);
                                    //is latest
                                    wbesPublishTimeString = atcMarginTRAS.CreatedOn.ToString("HH:mm");
                                    TimeSpan wbesPublishTime = TimeSpan.ParseExact(wbesPublishTimeString, @"hh\:mm", CultureInfo.InvariantCulture);
                                    TimeSpan currTimeBlockStartTime = TimeSpan.ParseExact(ancillaryShortfallKafkaModel.TimeblockStartTime, @"hh\:mm", CultureInfo.InvariantCulture);
                                    if (wbesPublishTime > currTimeBlockStartTime)
                                    {
                                        is_latest_2 = 1;
                                    }
                                    isSuccess = await Task.Run(() => _trasAncillaryRepo.InsertTrasWbesAtcDataRepo(atcMargin));
                                }
                                else //abort
                                {                                    
                                    TRASWbesAtcPullHistoryActivityModel shortfallData = new TRASWbesAtcPullHistoryActivityModel()
                                    {
                                        PullStatus = 5,
                                        PullEndTime = DateFunctionalities.GetPrintLogTime(),
                                        WbesPullAttemptCount = wbesPullAttemptCount,
                                        WbesPullStartTime = wbesPullStartTime,
                                        WbesPullEndTime = wbesPullEndTime,
                                        WbesRevisionNo = wbesRevisionNo,
                                        WbesScheduledPublisedhOn = wbesScheduledPublisedhOn,
                                        IS_LATEST = is_latest_2,
                                    };
                                    await Task.Run(() => _trasAncillaryRepo.UpsertTrasWbesAtcDataPullActivity(shortfallData, ancillaryShortfallKafkaModel.CurrentDatePullId));
                                }
                            }
                            else
                            {
                                //Notification send
                                if (wbesATCPullwbesATCPullCount95 >= 2)
                                {
                                    await Task.Run(() => _ancillaryService.TrasAtcDataPullNotification(-1, ancillaryShortfallKafkaModel.TimeBlockID, dateId));
                                }
                            }

                            //suceeded / failed message save
                            if ((isSuccess) || (atcMarginTRAS == null && status == "NO DATA"))
                            {
                                TRASWbesAtcPullHistoryActivityModel shortfallData = new TRASWbesAtcPullHistoryActivityModel()
                                {
                                    PullStatus = 2,
                                    PullEndTime = DateFunctionalities.GetPrintLogTime(),
                                    TopicName = topicName,
                                    WbesPullAttemptCount = wbesPullAttemptCount,
                                    WbesPullStartTime = wbesPullStartTime,
                                    WbesPullEndTime = wbesPullEndTime,
                                    WbesRevisionNo = wbesRevisionNo,
                                    WbesScheduledPublisedhOn = wbesScheduledPublisedhOn,
                                    IS_LATEST = is_latest_2,
                                    PullStatusDescription = isSuccess ? "WBES Pull Succeeded" : "WBES Pull Failed"
                                };
                                await Task.Run(() => _trasAncillaryRepo.UpsertTrasWbesAtcDataPullActivity(shortfallData, ancillaryShortfallKafkaModel.CurrentDatePullId));
                            }
                        }
                        else // second loop
                        {
                            if (atcMarginTRAS != null && status != "NO DATA")
                            {

                                atcMarginTRAS.LinkPathWiseDataList = atcMarginTRAS.LinkPathWiseDataList
                                    .Where(x => x.PathName != null && filteredPathNames.Contains(x.PathName.ToUpper()))
                                    .ToList();

                                wbesScheduledPublisedhOn = atcMarginTRAS.CreatedOn.ToString();
                                wbesRevisionNo = atcMarginTRAS.RevisionNo;

                                //same revision filter
                                int prevWbesRevNo = await Task.Run(() => _trasAncillaryRepo.GetTRASATCPullActiveWbesRevision(nextDayDateId));

                                if (!ancillaryShortfallKafkaModel.Is_Manual)
                                {
                                    if (prevWbesRevNo == wbesRevisionNo)
                                    {
                                        isPrevWbesVersionReceived = true;
                                    }
                                }

                                if (!isPrevWbesVersionReceived)
                                {
                                    atcMargin = getTRASAtcMarginMapping(atcMarginTRAS, ancillaryShortfallKafkaModel.NextDatePullId);
                                    //is latest
                                    wbesPublishTimeString = atcMarginTRAS.CreatedOn.ToString("HH:mm");
                                    TimeSpan wbesPublishTime = TimeSpan.ParseExact(wbesPublishTimeString, @"hh\:mm", CultureInfo.InvariantCulture);
                                    TimeSpan currTimeBlockStartTime = TimeSpan.ParseExact(ancillaryShortfallKafkaModel.TimeblockStartTime, @"hh\:mm", CultureInfo.InvariantCulture);
                                    if (wbesPublishTime > currTimeBlockStartTime)
                                    {
                                        is_latest_2 = 1;
                                    }
                                    isSuccess = await Task.Run(() => _trasAncillaryRepo.InsertTrasWbesAtcDataRepo(atcMargin));
                                }
                                else //abort
                                {
                                    TRASWbesAtcPullHistoryActivityModel shortfallData = new TRASWbesAtcPullHistoryActivityModel()
                                    {
                                        PullStatus = 5,
                                        PullEndTime = DateFunctionalities.GetPrintLogTime(),
                                        WbesPullAttemptCount = wbesPullAttemptCount,
                                        WbesPullStartTime = wbesPullStartTimeNext,
                                        WbesPullEndTime = wbesPullEndTimeNext,
                                        WbesRevisionNo = wbesRevisionNo,
                                        WbesScheduledPublisedhOn = wbesScheduledPublisedhOn,
                                        IS_LATEST = is_latest_2,
                                    };
                                    await Task.Run(() => _trasAncillaryRepo.UpsertTrasWbesAtcDataPullActivity(shortfallData, ancillaryShortfallKafkaModel.NextDatePullId));
                                }
                            }
                            else
                            {
                                //notification 
                                if (wbesATCPullwbesATCPullCount95 >= 2)
                                {
                                    await Task.Run(() => _ancillaryService.TrasAtcDataPullNotification(-1, ancillaryShortfallKafkaModel.TimeBlockID, dateId));
                                }
                            }
                            //suceeded / failed message save
                            if ((isSuccess) || (atcMarginTRAS == null && status == "NO DATA"))
                            {
                                TRASWbesAtcPullHistoryActivityModel shortfallData = new TRASWbesAtcPullHistoryActivityModel()
                                {
                                    PullStatus = 2,
                                    PullEndTime = DateFunctionalities.GetPrintLogTime(),
                                    TopicName = topicName,
                                    WbesPullAttemptCount = wbesPullAttemptCount,
                                    WbesPullStartTime = wbesPullStartTimeNext,
                                    WbesPullEndTime = wbesPullEndTimeNext,
                                    WbesRevisionNo = wbesRevisionNo,
                                    WbesScheduledPublisedhOn = wbesScheduledPublisedhOn,
                                    IS_LATEST = is_latest_2,
                                    PullStatusDescription = isSuccess ? "WBES Pull Succeeded" : "WBES Pull Failed"
                                };
                                await Task.Run(() => _trasAncillaryRepo.UpsertTrasWbesAtcDataPullActivity(shortfallData, ancillaryShortfallKafkaModel.NextDatePullId));
                            }
                        }
                    }
                }
                else
                {
                    bool issuccess = false;
                    bool isPrevWbesVersionReceived = false;
                    string status = "NO DATA";
                    //get the data
                    // set date and IsLink of inputs provided
                    integrationDetails.Date = DateFunctionalities.getDateInDashStringFormat(ancillaryShortfallKafkaModel.DateId);

                    //WBES pull count
                    wbesATCPullwbesATCPullCount = await Task.Run(() => _trasAncillaryRepo.GetTRASWbesATCDataPullCount(ancillaryShortfallKafkaModel.DateId, ancillaryShortfallKafkaModel.TimeBlockID));

                    //model.IsLink = congestionFilters.IsLink;
                    integrationDetails.ApiURL = _wbesPullGNASchedule.BaseUrl;
                    integrationDetails.ApiKey = _wbesPullGNASchedule.ApiKey;
                    integrationDetails.UserName = _wbesPullGNASchedule.UserName;
                    integrationDetails.Password = _wbesPullGNASchedule.Password;
                    wbesPullStartTime = DateFunctionalities.GetPrintLogTime();
                    (atcMarginTRAS, wbesPullAttemptCount, status) = await _ancillaryWbesApiService.FetchWbesTRASATCExternalSchedulData(integrationDetails, ancillaryShortfallKafkaModel.DateId);
                    wbesPullEndTime = DateFunctionalities.GetPrintLogTime();


                    if (atcMarginTRAS != null && status != "NO DATA")
                    {
                        //data filter
                        var filteredPathNames = new List<string>
                        {
                            "ER_IMPORT","ER_EXPORT","NER_IMPORT","NER_EXPORT","NR_IMPORT",
                            "NR_EXPORT","SR_IMPORT","SR_EXPORT","WR_IMPORT","WR_EXPORT"
                        };
                        atcMarginTRAS.LinkPathWiseDataList = atcMarginTRAS.LinkPathWiseDataList
                            .Where(x => x.PathName != null && filteredPathNames.Contains(x.PathName.ToUpper()))
                            .ToList();
                        wbesScheduledPublisedhOn = atcMarginTRAS.CreatedOn.ToString();
                        wbesRevisionNo = atcMarginTRAS.RevisionNo;
                        //same revision filter
                        int prevWbesRevNo = await Task.Run(() => _trasAncillaryRepo.GetTRASATCPullActiveWbesRevision(ancillaryShortfallKafkaModel.DateId));

                        if (!ancillaryShortfallKafkaModel.Is_Manual)
                        {
                            if (prevWbesRevNo == wbesRevisionNo)
                            {
                                isPrevWbesVersionReceived = true;
                            }
                        }

                        if (!isPrevWbesVersionReceived)
                        {
                            //processing the data
                            atcMargin = getTRASAtcMarginMapping(atcMarginTRAS, ancillaryShortfallKafkaModel.CurrentDatePullId);
                            //is latest
                            wbesPublishTimeString = atcMarginTRAS.CreatedOn.ToString("HH:mm");
                            TimeSpan wbesPublishTime = TimeSpan.ParseExact(wbesPublishTimeString, @"hh\:mm", CultureInfo.InvariantCulture);
                            TimeSpan currTimeBlockStartTime = TimeSpan.ParseExact(ancillaryShortfallKafkaModel.TimeblockStartTime, @"hh\:mm", CultureInfo.InvariantCulture);
                            if (wbesPublishTime > currTimeBlockStartTime)
                            {
                                is_latest = 1;
                            }

                            //save the data
                             issuccess = await Task.Run(() => _trasAncillaryRepo.InsertTrasWbesAtcDataRepo(atcMargin));
                            
                        }
                        else //abort
                        {
                            TRASWbesAtcPullHistoryActivityModel shortfallData = new TRASWbesAtcPullHistoryActivityModel()
                            {
                                PullStatus = 5,
                                PullEndTime = DateFunctionalities.GetPrintLogTime(),
                                WbesPullAttemptCount = wbesPullAttemptCount,
                                WbesPullStartTime = wbesPullStartTime,
                                WbesPullEndTime = wbesPullEndTime,
                                WbesRevisionNo = wbesRevisionNo,
                                WbesScheduledPublisedhOn = wbesScheduledPublisedhOn,
                                IS_LATEST = is_latest,
                            };
                            await Task.Run(() => _trasAncillaryRepo.UpsertTrasWbesAtcDataPullActivity(shortfallData, ancillaryShortfallKafkaModel.CurrentDatePullId));
                        }
                    }
                    else
                    {
                        //trigger the notification
                        if (wbesATCPullwbesATCPullCount >= 2)
                        {
                            await Task.Run(() => _ancillaryService.TrasAtcDataPullNotification(-1, ancillaryShortfallKafkaModel.TimeBlockID, ancillaryShortfallKafkaModel.DateId));
                        }
                    }

                    if ((issuccess) || (atcMarginTRAS == null && status == "NO DATA"))
                    {
                        TRASWbesAtcPullHistoryActivityModel shortfallData = new TRASWbesAtcPullHistoryActivityModel()
                        {
                            PullStatus = 2,
                            PullEndTime = DateFunctionalities.GetPrintLogTime(),
                            TopicName = topicName,
                            WbesPullAttemptCount = wbesPullAttemptCount,
                            WbesPullStartTime = wbesPullStartTime,
                            WbesPullEndTime = wbesPullEndTime,
                            WbesRevisionNo = wbesRevisionNo,
                            WbesScheduledPublisedhOn = wbesScheduledPublisedhOn,
                            IS_LATEST = is_latest,
                            PullStatusDescription = issuccess ? "WBES Pull Succeeded" : "WBES Pull Failed"
                        };
                        await Task.Run(() => _trasAncillaryRepo.UpsertTrasWbesAtcDataPullActivity(shortfallData, ancillaryShortfallKafkaModel.CurrentDatePullId));
                    }
                }

                #endregion

                //log success
                TRASGeneralExceptionModel trasException = new TRASGeneralExceptionModel()
                {
                    ExecTime = DateFunctionalities.GetPrintLogTime(),
                    DateID = ancillaryShortfallKafkaModel.DateId,
                    ExceptionType = $"process {methodName} completed for CENTRAL-WBES",
                    ExceptionMessage = methodName + " - process completed for CENTRAL-WBES",
                    ExceptionCategoryID = (int)TrasGeneralExceptionEnum.TRAS_WBES_ATC_DATA_PULL_JOB
                };
                await _ancillaryActivityLog.SaveTRASGeneralExecptionActivityLog(trasException);
            }
            catch (Exception ex)
            {
                TRASWbesAtcPullHistoryActivityModel data = new TRASWbesAtcPullHistoryActivityModel()
                {
                    PullStatus = 8, //failed
                    PullEndTime = DateFunctionalities.GetPrintLogTime(),
                };
                await Task.Run(() => _trasAncillaryRepo.UpsertTrasWbesAtcDataPullActivity(data, ancillaryShortfallKafkaModel.CurrentDatePullId));
                if (ancillaryShortfallKafkaModel.TimeBlockID == 93 || ancillaryShortfallKafkaModel.TimeBlockID == 94 || ancillaryShortfallKafkaModel.TimeBlockID == 95 || ancillaryShortfallKafkaModel.TimeBlockID == 96)
                {
                    await Task.Run(() => _trasAncillaryRepo.UpsertTrasWbesAtcDataPullActivity(data, ancillaryShortfallKafkaModel.NextDatePullId));
                }

                _logger.LogError("Error in " + methodName + " :: " + ex.StackTrace + " :: " + ex.Message);

                //save into tras despatch exception table

                TRASGeneralExceptionModel trasException = new TRASGeneralExceptionModel()
                {
                    ExecTime = DateFunctionalities.GetPrintLogTime(),
                    DateID = ancillaryShortfallKafkaModel.DateId,
                    ExceptionType = string.IsNullOrEmpty(currentRLDCName) ? $"process {methodName} failed" : $"process {methodName} failed for - " + currentRLDCName,
                    ExceptionMessage = string.IsNullOrEmpty(currentRLDCName) ? methodName + " - process failed - " + ex.Message : methodName + " - process failed for - " + currentRLDCName + " - " + ex.Message,
                    ExceptionCategoryID = (int)TrasGeneralExceptionEnum.TRAS_WBES_ATC_DATA_PULL_JOB
                };
                await _ancillaryActivityLog.SaveTRASGeneralExecptionActivityLog(trasException);


                kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.Ancillary,
                    (int)KafkaRequestStatus.Completed, topicName, Guid.Parse(ancillaryShortfallKafkaModel.ReqId), "", ancillaryShortfallKafkaModel.ReqId,
                    ancillaryShortfallKafkaModel, true, (int)KafkaResponseStatus.Failed, ex.Message);
                    await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));
                    await Task.Run(() => _logMonitoringService.SaveAuditLogMonitoring(moduleName, topicName, ancillaryShortfallKafkaModel.ReqId, ex.Message, ex.StackTrace, "", (int)LogMonitoringSeverity.Failure, ancillaryShortfallKafkaModel.ReqId));
            }
        }
        private List<TRASATCMarginDataModel> getTRASAtcMarginMapping(TRAS_ATC_MARGIN_MODEL atcMarginRTM, int twaphId)
        {
            List<TRASATCMarginDataModel> atcMargin = new List<TRASATCMarginDataModel>();

            foreach (var data in atcMarginRTM.LinkPathWiseDataList)
            {
                atcMargin.Add(new TRASATCMarginDataModel()
                {
                    EffectiveForDate = DateFunctionalities.getDateInDateFormat(atcMarginRTM.Date.Replace("-", "/")),
                    RevisionNo = atcMarginRTM.RevisionNo,
                    LinkName = data.PathName,
                    NetAmount = string.Join(",", data.NetAmount.Select(x => Math.Truncate(x * 100) / 100)),
                    ATCAmount = string.Join(",", data.ATCAmount.Select(x => Math.Truncate(x * 100) / 100)),
                    ATCMarginAmount = string.Join(",", data.ATCMarginAmount.Select(x => Math.Truncate(x * 100) / 100)),
                    TwaphId = twaphId,
                    WBESPublishedOn = atcMarginRTM.CreatedOn.ToString(),
                    AtcFetchDateId = DateFunctionalities.getDashedDateInNumberFormat(atcMarginRTM.Date)
                });
            }
            return atcMargin;
        }
    }
}
