using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NOAR.INFRA.Enums;
using NOAR.INFRA.Exceptions;
using NOAR.INFRA.Models.DataModels;
using NOAR.INFRA.Models.ViewModels;
using NOAR.INFRA.Repo;
using NOAR.INFRA.Service;
using NOAR.INFRA.Utilities;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using System.Net.Http;

namespace AncillaryScheduledJobs2.Jobs
{
    [DisallowConcurrentExecution]
    public class TRASDespatchDataSyncJob : IJob
    {
        private readonly ILogger<TRASDespatchDataSyncJob> _logger;
        public IServiceProvider _services { get; }
        public IConfiguration _config { get; }

        public TRASDespatchDataSyncJob(ILogger<TRASDespatchDataSyncJob> logger, IServiceProvider services, IConfiguration config)
        {
            _logger = logger;
            _services = services;
            _config = config;
        }
        public async Task Execute(IJobExecutionContext context)
        {
            _logger.LogInformation($"{UtilConstants.METHOD_ENTRY}:: TRASDespatchDataSyncJob");
            using (var scope = _services.CreateScope())
            {
                var _timeblockService = scope.ServiceProvider
                    .GetRequiredService<ITimeblockService>();
                var _userRepo = scope.ServiceProvider
                    .GetRequiredService<IUserRepo>();
                var _dataSyncProducer = scope.ServiceProvider
                   .GetRequiredService<IKafkaProducer<string>>();
                var _kafkaRequestRepo = scope.ServiceProvider
                    .GetRequiredService<IKafkaRequestRepo>();
                try
                {
                    DateTime currentTime = DateTime.UtcNow.AddMinutes(UtilConstants.UTC_IST_TIME_GAP_MINUTE);
                    string date = DateFunctionalities.getDateInStringFormat(currentTime);
                    #region SYNC API CALL - 
                    /*string websiteName = _config.GetSection("AncillaryURL").Get<string>();
                    string URI = $"{websiteName}/api/external-services-api/SyncTRASDispatchData?date={date}&TP_CLIENT_KEY=NA";

                    //Call this URL
                    _logger.LogInformation($"External URL : {URI}");
                    using (var httpClientHandler = new HttpClientHandler())
                    {
                        httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => { return true; };
                        using (var _httpClient = new HttpClient(httpClientHandler))
                        {
                            _httpClient.Timeout = TimeSpan.FromMinutes(1);

                            var result = _httpClient.PostAsync(URI, null).Result;
                            if (result.StatusCode != System.Net.HttpStatusCode.OK)
                            {
                                var ex = result.Content.ReadAsStringAsync().Result;
                                _logger.LogError(ex);
                                throw new Exception("There is problem fetching despatch Prod Data " + ex);
                            }

                        }
                    }
                    */
                    #endregion

                    string reqId = Guid.NewGuid().ToString();

                    bool producedUp = await Task.Run(() => _dataSyncProducer.WriteMessage(date, UtilConstants.TOPIC_PROD_DISPATCH_DATA_SYNC));
                    if (producedUp)
                    {
                        KafkaRequestModel kafkaData = KafkaUtil<string>.populateKafkaRequestModel((int)ModuleType.Ancillary,
                            (int)KafkaRequestStatus.Initiated, UtilConstants.TOPIC_PROD_DISPATCH_DATA_SYNC, Guid.Parse(reqId), "", reqId,
                            date, false);
                        await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));
                    }
                    _logger.LogInformation("Successfully Executed : TRASDespatchDataSyncJob");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex.StackTrace);
                    
                }
            }
            _logger.LogInformation($"{UtilConstants.METHOD_EXIT}:: TRASDespatchDataSyncJob");
        }
    }
}
