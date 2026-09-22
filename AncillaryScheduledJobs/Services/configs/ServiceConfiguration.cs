using Application.Common.Models;
using Application.Common.Repositories;
using Application.Common.Repositories.Implementations;
using Application.Common.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NOAR.INFRA.Models.DataModels;
using NOAR.INFRA.Models.ViewModels;
using NOAR.INFRA.Models.ViewModels.ApplicationViewModels;
using NOAR.INFRA.Models.ViewModels.NOCViewModels;
using NOAR.INFRA.Repo;
using NOAR.INFRA.Repo.impl;
using NOAR.INFRA.Repositories;
using NOAR.INFRA.Repositories.impl;
using NOAR.INFRA.Service;
using NOAR.INFRA.Service.impl;
using NOAR.INFRA.Services;
using NOAR.INFRA.Services.impl;
using Quartz;
using Quartz.Impl;
using Quartz.Spi;
using StackExchange.Redis;
using AncillaryScheduledJobs.Jobs;
using AncillaryScheduledJobs.Repos.Implementations;
using AncillaryScheduledJobs.Repos;
using AncillaryScheduledJobs.Services.Impl;

namespace AncillaryScheduledJobs.Services.configs
{
    public static class ServiceConfiguration
    {
        public static void AddSingletonServices(this IServiceCollection services, IConfiguration Configuration)
        {
            services.AddHostedService<QuartzHostedService>();
            // Add Quartz services
            services.AddSingleton<IJobFactory, JobFactory>();
            services.AddSingleton<ISchedulerFactory, StdSchedulerFactory>();
            // Add jobs            
            services.AddSingleton<AncillaryAutoJob>();
            services.AddSingleton(new JobSchedule(
                jobType: typeof(AncillaryAutoJob),
                cronExpression: Configuration.GetValue<string>("ASAutoJobCronExpression")));

            services.AddSingleton<TRASRequirementRTMAutoApproveJob>();
            services.AddSingleton(new JobSchedule(
                jobType: typeof(TRASRequirementRTMAutoApproveJob),
                cronExpression: Configuration.GetValue<string>("TRASRequirementRTMAutoApproveJobExpression")));

            services.AddSingleton<TRASRequirementDAMAutoApproveJob>();
            services.AddSingleton(new JobSchedule(
                jobType: typeof(TRASRequirementDAMAutoApproveJob),
                cronExpression: Configuration.GetValue<string>("TRASRequirementDAMAutoApproveJobExpression")));

            services.AddSingleton<TRASRequirementJobRTM>();
            services.AddSingleton(new JobSchedule(
                jobType: typeof(TRASRequirementJobRTM),
                cronExpression: Configuration.GetValue<string>("TRASReqRTMReminderMailJobExpression")));

            services.AddSingleton<TRASRequirementJobDAM>();
            services.AddSingleton(new JobSchedule(
                jobType: typeof(TRASRequirementJobDAM),
                cronExpression: Configuration.GetValue<string>("TRASReqDAMReminderMailJobExpression")));

            services.AddSingleton<TRASDespatchDataSyncJob>();
            services.AddSingleton(new JobSchedule(
                jobType: typeof(TRASDespatchDataSyncJob),
                cronExpression: Configuration.GetValue<string>("TRASDespatchDataSyncJobCronExpression")));

            services.AddSingleton<TRASDataMoverJob>();
            services.AddSingleton(new JobSchedule(
                jobType: typeof(TRASDataMoverJob),
                cronExpression: Configuration.GetValue<string>("TRASDataMoverJobCronExpression")));

            services.AddSingleton<AncillaryGeneratorDataSaveJob>();
            services.AddSingleton(new JobSchedule(
                jobType: typeof(AncillaryGeneratorDataSaveJob),
                cronExpression: Configuration.GetValue<string>("ASGeneratorDataSaveJobCronExpression")));

            services.AddSingleton<TRASCopyNonGASGeneratorRateDataJob>();
            services.AddSingleton(new JobSchedule(
                jobType: typeof(TRASCopyNonGASGeneratorRateDataJob),
                cronExpression: Configuration.GetValue<string>("TRASCopyNonGASGeneratorRateDataJobExpression")));

            services.AddSingleton<TRASCopyGASGeneratorRateDataJob>();
            services.AddSingleton(new JobSchedule(
                jobType: typeof(TRASCopyGASGeneratorRateDataJob),
                cronExpression: Configuration.GetValue<string>("TRASCopyGASGeneratorRateDataJobExpression")));

            services.AddSingleton<AncillaryGeneratorShortfallCalculatorJob>();
            services.AddSingleton(new JobSchedule(
                jobType: typeof(AncillaryGeneratorShortfallCalculatorJob),
                cronExpression: Configuration.GetValue<string>("AncillaryGeneratorShortfallCalculatorJobCronExpression")));

            //removing intra state data pull job on 30/01/2025

            //services.AddSingleton<TRASIntraStateDataPullJob>();
            //services.AddSingleton(new JobSchedule(
            //    jobType: typeof(TRASIntraStateDataPullJob),
            //    cronExpression: Configuration.GetValue<string>("TRASIntraStateDataPullJobCronExpression")));

            services.AddSingleton<RTMClearingCheckJob>();
            services.AddSingleton(new JobSchedule(
                jobType: typeof(RTMClearingCheckJob),
                cronExpression: Configuration.GetValue<string>("RTMClearingCheckJobExpression")));

            services.AddSingleton<TRASGeneratorScheduleDataRemoveJob>();
            services.AddSingleton(new JobSchedule(
                jobType: typeof(TRASGeneratorScheduleDataRemoveJob),
                cronExpression: Configuration.GetValue<string>("TRASGeneratorScheduleDataRemoveJobCronExpression")));
                
            services.AddSingleton<AncillaryAtcDataSaveJob>();
            services.AddSingleton(new JobSchedule(
                jobType: typeof(AncillaryAtcDataSaveJob),
                cronExpression: Configuration.GetValue<string>("TRASWbesAtcDataSaveJobCronExpression")));

        }
        public static void AddScopedServices(this IServiceCollection services)
        {

            #region Service Injections 
            services.AddScoped<IAncillaryActivityLogService, AncillaryActivityLogService>();
            services.AddScoped<ITimeblockService, TimeblockService>();
            services.AddScoped<IAncillaryService, AncillaryService>();
            services.AddScoped<ITimeblockService, TimeblockService>();
            services.AddScoped<ITRASAncillaryService, TRASAncillaryService>();
            services.AddScoped<IExcelService, ExcelService>();
            services.AddScoped<ITRASAncillaryService, TRASAncillaryService>();
            services.AddScoped<ITRASEmailServices, TRASEmailServices>();
            services.AddScoped<ITRASRequirementService, TRASRequirementService>();
            services.AddScoped<ITRASDataMoverService, TRASDataMoverService>();
            services.AddScoped<IDateTimeService, DateTimeService>();
            services.AddScoped<IAncillaryWbesApiService, AncillaryWbesApiService>();
            services.AddScoped<ICollectiveActivityLog, CollectiveActivityLog>();
            #endregion

            #region Repository Injections
            services.AddScoped<IKafkaRequestRepo, KafkaRequestRepo>();            
            services.AddScoped<ITRASAncillaryRepo, TRASAncillaryRepo>();
            services.AddScoped<IAncillaryActivityLogRepo, AncillaryActivityLogRepo>();
            services.AddScoped<ITimeBlockRepo, TimeBlockRepo>();
            services.AddScoped<IConfigValueRepo, ConfigValueRepo>();
            services.AddScoped<IAncillaryRepo, AncillaryRepo>();
            services.AddScoped<IDataFetcherRepo, DataFetcherRepo>();
            services.AddScoped<ITRASRequirementRepo, TRASRequirementRepo>();
            services.AddScoped<IUserRepo, UserRepo>();
            services.AddScoped<ITRASDataFetcherRepo, TRASDataFetcherRepo>();
            services.AddScoped<ITRASDataMoverRepo, TRASDataMoverRepo>();
            services.AddScoped<IMasterDataRepo, MasterDataRepo>();
            services.AddScoped<IWBESMappingRepo, WbesMapping>();
            services.AddScoped<IDamActivityLogRepo, DAMActivityLogRepo>();
            #endregion

            #region Kafka Injections
            services.AddScoped<IKafkaProducer<TRASDespatchKafkaRequestModel>, KafkaProducer<TRASDespatchKafkaRequestModel>>();
            services.AddScoped<IKafkaProducer<TRASShortfallKafkaRequestModel>, KafkaProducer<TRASShortfallKafkaRequestModel>>();
            services.AddScoped<IKafkaProducer<SendEmailObject>, KafkaProducer<SendEmailObject>>();
            services.AddScoped<IKafkaProducer<NotificationRequest>, KafkaProducer<NotificationRequest>>();
            services.AddScoped<IKafkaProducer<string>, KafkaProducer<string>>();
            services.AddScoped<IKafkaProducer<TRASEmergencyPriorityKafkaRequestModel>, KafkaProducer<TRASEmergencyPriorityKafkaRequestModel>>();
            services.AddScoped<IKafkaProducer<SMSList>, KafkaProducer<SMSList>>();
            services.AddScoped<IKafkaProducer<TRASEmergencyPriorityDespatchKafkaRequestModel>, KafkaProducer<TRASEmergencyPriorityDespatchKafkaRequestModel>>();
            services.AddScoped<IKafkaProducer<ClearingReqModel>, KafkaProducer<ClearingReqModel>>();

            #endregion

        }
        public static void AddTransientServices(this IServiceCollection services, IConfigurationSection section)
        {
            services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer
               .Connect(section["RedisUri"]));
        }
    }
}
