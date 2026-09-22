using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using NOAR.INFRA.Models.DataModels;
using NOAR.INFRA.Services;
using NOAR.INFRA.Services.impl;
using NOAR.INFRA.Utilities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AncillaryDataPullConsumerAPI.Service.impl
{
    public class AncillaryDataPullConsumerBackgroundService : BackgroundService
    {
        private readonly IConfiguration _config;
        private readonly IServiceProvider _services;
        public AncillaryDataPullConsumerBackgroundService(IConfiguration config, IServiceProvider services)
        {
            _config = config;
            _services = services;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await ProcessTopics(stoppingToken);
        }

        private async Task ProcessTopics(CancellationToken stoppingToken)
        {
            string[] topics = { 
                                //UtilConstants.TOPIC_TRAS_ERLDC_GENERATOR_DATA
                                //,UtilConstants.TOPIC_TRAS_WRLDC_GENERATOR_DATA
                                //, UtilConstants.TOPIC_TRAS_NRLDC_GENERATOR_DATA
                                //,UtilConstants.TOPIC_TRAS_SRLDC_GENERATOR_DATA
                                //, UtilConstants.TOPIC_TRAS_NERLDC_GENERATOR_DATA,
                                UtilConstants.TOPIC_TRAS_GENERATORS_FLAGS_DATA_PULL
                                , UtilConstants.TOPIC_TRAS_CENTRAL_WBES_GENERATOR_DATA,
                                UtilConstants.TOPIC_TRAS_INTRA_STATE_NLDC_GENERATOR_DATA,
                                UtilConstants.TOPIC_TRAS_WBES_ATC_DATA
            };
            string msg;            
            TRASShortfallKafkaRequestModel ancillaryShortfallKafkaModel;
            using (var scope = _services.CreateScope())
            {                
                var _ancillaryService =
                    scope.ServiceProvider
                        .GetRequiredService<IAncillaryDataPullService>();

                IKafkaConsumer consumer = new KafkaConsumer(_config, topics);
                while (true)
               {
                    try
                    {
                        Dictionary<string, string> msgMap = await consumer.ReadMessage(stoppingToken);

                        //Shortfall Dashboard
                        if (msgMap != null && msgMap.TryGetValue(UtilConstants.TOPIC_TRAS_CENTRAL_WBES_GENERATOR_DATA, out msg))
                        {
                            ancillaryShortfallKafkaModel = JsonConvert.DeserializeObject<TRASShortfallKafkaRequestModel>(msg);
                            await _ancillaryService.SaveAncillaryGeneratorShortfallData(ancillaryShortfallKafkaModel, UtilConstants.TOPIC_TRAS_CENTRAL_WBES_GENERATOR_DATA);
                        }
                        //else if (msgMap != null && msgMap.TryGetValue(UtilConstants.TOPIC_TRAS_ERLDC_GENERATOR_DATA, out msg))
                        //{
                        //    ancillaryShortfallKafkaModel = JsonConvert.DeserializeObject<TRASShortfallKafkaRequestModel>(msg);
                        //    await _ancillaryService.SaveAncillaryGeneratorShortfallData(ancillaryShortfallKafkaModel, UtilConstants.TOPIC_TRAS_ERLDC_GENERATOR_DATA);
                        //}
                        //else if (msgMap != null && msgMap.TryGetValue(UtilConstants.TOPIC_TRAS_WRLDC_GENERATOR_DATA, out msg))
                        //{
                        //    ancillaryShortfallKafkaModel = JsonConvert.DeserializeObject<TRASShortfallKafkaRequestModel>(msg);
                        //    await _ancillaryService.SaveAncillaryGeneratorShortfallData(ancillaryShortfallKafkaModel, UtilConstants.TOPIC_TRAS_WRLDC_GENERATOR_DATA);
                        //}
                        //else if (msgMap != null && msgMap.TryGetValue(UtilConstants.TOPIC_TRAS_NRLDC_GENERATOR_DATA, out msg))
                        //{
                        //    ancillaryShortfallKafkaModel = JsonConvert.DeserializeObject<TRASShortfallKafkaRequestModel>(msg);
                        //    await _ancillaryService.SaveAncillaryGeneratorShortfallData(ancillaryShortfallKafkaModel, UtilConstants.TOPIC_TRAS_NRLDC_GENERATOR_DATA);
                        //}
                        //else if (msgMap != null && msgMap.TryGetValue(UtilConstants.TOPIC_TRAS_SRLDC_GENERATOR_DATA, out msg))
                        //{
                        //    ancillaryShortfallKafkaModel = JsonConvert.DeserializeObject<TRASShortfallKafkaRequestModel>(msg);
                        //    await _ancillaryService.SaveAncillaryGeneratorShortfallData(ancillaryShortfallKafkaModel, UtilConstants.TOPIC_TRAS_SRLDC_GENERATOR_DATA);
                        //}
                        //else if (msgMap != null && msgMap.TryGetValue(UtilConstants.TOPIC_TRAS_NERLDC_GENERATOR_DATA, out msg))
                        //{
                        //    ancillaryShortfallKafkaModel = JsonConvert.DeserializeObject<TRASShortfallKafkaRequestModel>(msg);
                        //    await _ancillaryService.SaveAncillaryGeneratorShortfallData(ancillaryShortfallKafkaModel, UtilConstants.TOPIC_TRAS_NERLDC_GENERATOR_DATA);
                        //}
                        //End
                        //Shortfall Generator Flag Pull
                        else if (msgMap != null && msgMap.TryGetValue(UtilConstants.TOPIC_TRAS_GENERATORS_FLAGS_DATA_PULL, out msg))
                        {
                            ancillaryShortfallKafkaModel = JsonConvert.DeserializeObject<TRASShortfallKafkaRequestModel>(msg);
                            //stop calling NLDC API for Techmin Support Validate Update
                            //await _ancillaryService.PullGeneratorsFlagData(ancillaryShortfallKafkaModel, UtilConstants.TOPIC_TRAS_GENERATORS_FLAGS_DATA_PULL);
                        }
                        else if (msgMap != null && msgMap.TryGetValue(UtilConstants.TOPIC_TRAS_INTRA_STATE_NLDC_GENERATOR_DATA, out msg))
                        {
                            ancillaryShortfallKafkaModel = JsonConvert.DeserializeObject<TRASShortfallKafkaRequestModel>(msg);
                            await _ancillaryService.SaveTRASIntraStateData(ancillaryShortfallKafkaModel, UtilConstants.TOPIC_TRAS_INTRA_STATE_NLDC_GENERATOR_DATA);
                        }
                        else if (msgMap != null && msgMap.TryGetValue(UtilConstants.TOPIC_TRAS_WBES_ATC_DATA, out msg))
                        {
                            ancillaryShortfallKafkaModel = JsonConvert.DeserializeObject<TRASShortfallKafkaRequestModel>(msg);
                            await _ancillaryService.SaveAncillaryATCDataKafkaConsumerService(ancillaryShortfallKafkaModel, UtilConstants.TOPIC_TRAS_WBES_ATC_DATA);
                        }
                        //End
                    }
                    catch (Exception ex)
                    {
                        //log error in nosql db
                        _logger.LogInformation(ex.message);
                    }
                }
            }

        }
    }
}
