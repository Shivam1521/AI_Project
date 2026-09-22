using AncillaryDataPullConsumerAPI.Repositories;
using AncillaryDataPullConsumerAPI.Repositories.impl;
using AncillaryDataPullConsumerAPI.Service.impl;
using AncillaryDataPullConsumerAPI.Services;
using AncillaryDataPullConsumerAPI.Services.impl;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NOAR.INFRA.Models.DataModels;
using NOAR.INFRA.Models.ViewModels;
using NOAR.INFRA.Repo;
using NOAR.INFRA.Repo.impl;
using NOAR.INFRA.Repositories;
using NOAR.INFRA.Repositories.impl;
using NOAR.INFRA.Service;
using NOAR.INFRA.Service.impl;
using NOAR.INFRA.Services;
using NOAR.INFRA.Services.impl;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AncillaryDataPullRepo = AncillaryDataPullConsumerAPI.Repositories.impl.AncillaryDataPullRepo;
using AncillaryDataPullService = AncillaryDataPullConsumerAPI.Services.impl.AncillaryDataPullService;
using IAncillaryRepo = AncillaryDataPullConsumerAPI.Repositories.IAncillaryDataPullRepo;
using IInfraAncillaryService = NOAR.INFRA.Service.IAncillaryService;
using IInfraAncillaryRepo = NOAR.INFRA.Repo.IAncillaryRepo;
using InfraAncillaryRepo = NOAR.INFRA.Repo.impl.AncillaryRepo;
using InfraAncillaryService = NOAR.INFRA.Service.impl.AncillaryService;
using AncillaryDataPullConsumerAPI.Service;

namespace AncillaryDataPullConsumerAPI.Service.Configs
{
    public static class ServiceConfiguration
    {
        public static void AddTransientServices(this IServiceCollection services, IConfigurationSection section)
        {

            services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer
               .Connect(section["RedisUri"]));
        }

        public static void AddScopedServices(this IServiceCollection services)
        {
            #region Service Injections
            services.AddScoped<IKafkaProducer<SendEmailObject>, KafkaProducer<SendEmailObject>>();
            services.AddScoped<IWbesEndPointService, WbesEndPointService>();
            services.AddScoped<ITimeblockService, TimeblockService>();
            services.AddScoped<ICollectiveActivityLog, CollectiveActivityLog>();
            services.AddScoped<IKafkaProducer<NotificationRequest>, KafkaProducer<NotificationRequest>>();
            services.AddScoped<IDateTimeService, DateTimeService>();
            services.AddScoped<IKafkaProducer<WorkflowCollectiveViewModel>, KafkaProducer<WorkflowCollectiveViewModel>>();
            services.AddScoped<ILogMonitoringService, LogMonitoringService>();
            services.AddScoped<IAncillaryDataPullService, AncillaryDataPullService>();
            services.AddScoped<IGAMSEndPointService, GAMSEndPointService>();
            services.AddScoped<ICacheService<TRASClearingActivityModel>, CacheService<TRASClearingActivityModel>>();
            services.AddScoped<IAncillaryActivityLogService, AncillaryActivityLogService>();
            services.AddScoped<ITRASAncillaryService, TRASAncillaryService>();
            services.AddScoped<IExcelService, ExcelService>();
            services.AddScoped<IAncillaryWbesApiService, AncillaryWbesApiService>();
            services.AddScoped<IKafkaProducer<SMSList>, KafkaProducer<SMSList>>();
            services.AddScoped<IKafkaProducer<AncillaryShortfallModels>, KafkaProducer<AncillaryShortfallModels>>();
            services.AddScoped<IKafkaProducer<TRASDespatchKafkaRequestModel>, KafkaProducer<TRASDespatchKafkaRequestModel>>();
            services.AddScoped<IInfraAncillaryService, InfraAncillaryService>();
            services.AddScoped<IKafkaProducer<TRASShortfallKafkaRequestModel>, KafkaProducer<TRASShortfallKafkaRequestModel>>();
            services.AddScoped<IKafkaProducer<TRASEmergencyPriorityKafkaRequestModel>, KafkaProducer<TRASEmergencyPriorityKafkaRequestModel>>();
            services.AddScoped<IKafkaProducer<TRASEmergencyPriorityDespatchKafkaRequestModel>, KafkaProducer<TRASEmergencyPriorityDespatchKafkaRequestModel>>();


            #endregion

            #region repo injections
            services.AddScoped<IKafkaRequestRepo, KafkaRequestRepo>();
            services.AddScoped<IUserRepo, UserRepo>();
            services.AddScoped<IWBESMappingRepo, WbesMapping>();
            services.AddScoped<IWbesApplicationRepo, WbesApplicationRepo>();
            services.AddScoped<ITimeBlockRepo, TimeBlockRepo>();
            services.AddScoped<IConfigValueRepo, ConfigValueRepo>();
            services.AddScoped<IMasterDataRepo, MasterDataRepo>();
            services.AddScoped<IWBESPowerExchangeRepo, WBESPowerExchangeRepo>();
            services.AddScoped<IDamActivityLogRepo, DAMActivityLogRepo>();
            services.AddScoped<IPowerExchangeInfraRepo, PowerExchangeInfraRepo>();
            services.AddScoped<ILogMonitoringRepo, LogMonitoringRepo>();
            services.AddScoped<IAncillaryRepo, AncillaryDataPullRepo>();
            services.AddScoped<IRedisRepo, RedisRepo>();
            services.AddScoped<IAncillaryActivityLogRepo, AncillaryActivityLogRepo>();
            services.AddScoped<ITRASAncillaryRepo, TRASAncillaryRepo>();
            services.AddScoped<IInfraAncillaryRepo, InfraAncillaryRepo>();
            #endregion
        }

        public static void AddHostedServices(this IServiceCollection services)
        {
            services.AddHostedService<AncillaryDataPullConsumerBackgroundService>();
        }

        public static void AddSingletonServices(this IServiceCollection services)
        {

        }
    }
}
