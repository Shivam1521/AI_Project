using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NOAR.INFRA.Enums;
using NOAR.INFRA.Models.DataModels;
using NOAR.INFRA.Repo;
using NOAR.INFRA.Service;
using NOAR.INFRA.Services;
using NOAR.INFRA.Utilities;
using Quartz;
using System;
using System.Threading.Tasks;

namespace AncillaryScheduledJobs2.Jobs
{
    [DisallowConcurrentExecution]
    public class AncillaryGeneratorShortfallCalculatorJob : IJob
    {
        private readonly ILogger<AncillaryGeneratorShortfallCalculatorJob> _logger;
        public IServiceProvider _services { get; }

        public AncillaryGeneratorShortfallCalculatorJob(ILogger<AncillaryGeneratorShortfallCalculatorJob> logger, IServiceProvider services)
        {
            _logger = logger;
            _services = services;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            const string _methodName = "Ancillary_Generator_Shortfall_Calculator_Job";
            _logger.LogInformation(UtilConstants.METHOD_ENTRY + _methodName);
            using (var scope = _services.CreateScope())
            {
                var _kafkaRequestRepo = scope.ServiceProvider
                        .GetRequiredService<IKafkaRequestRepo>();
                var _ancillaryShortfallKafkaProducer = scope.ServiceProvider
                    .GetRequiredService<IKafkaProducer<TRASShortfallKafkaRequestModel>>();

                var _trasAncillaryRepo = scope.ServiceProvider
                    .GetRequiredService<ITRASAncillaryRepo>();
                var _ancillaryActivityLogSvc = scope.ServiceProvider
                    .GetRequiredService<IAncillaryActivityLogService>();

                DateTime currentTime = DateTime.UtcNow.AddMinutes(UtilConstants.UTC_IST_TIME_GAP_MINUTE);
                int dateId = DateFunctionalities.getDateInNumberFormat(currentTime);

                try
                {
                    //write request to kafka
                    string reqId = Guid.NewGuid().ToString();
                    TRASShortfallKafkaRequestModel asShortfallKafkaObject = new TRASShortfallKafkaRequestModel()
                    {
                        DateId = dateId,
                        ReqId = reqId
                    };
                    bool produced = false; // await Task.Run(() => _ancillaryShortfallKafkaProducer.WriteMessage(asShortfallKafkaObject, UtilConstants.TOPIC_TRAS_GENERATORS_SHORTFALL_CALCULATION_FROM_SCHEDULER));
                    if (produced)
                    {
                        _logger.LogInformation(_methodName + " Writing request in Kafka completed for Generartor shortfall calculation from Scheduler");
                        KafkaRequestModel kafkaData = KafkaUtil<TRASShortfallKafkaRequestModel>.populateKafkaRequestModel((int)ModuleType.ExternalServices,
                            (int)KafkaRequestStatus.Initiated, UtilConstants.TOPIC_TRAS_GENERATORS_SHORTFALL_CALCULATION_FROM_SCHEDULER, Guid.Parse(reqId), "", reqId,
                            asShortfallKafkaObject, false);
                        await Task.Run(() => _kafkaRequestRepo.SaveRequest(kafkaData));

                        //log success
                        TRASGeneralExceptionModel trasException = new TRASGeneralExceptionModel()
                        {
                            ExecTime = DateFunctionalities.GetPrintLogTime(),
                            DateID = dateId,
                            ExceptionType = $"ScheduledJob process {_methodName} initiated for Generartor shortfall calculation",
                            ExceptionMessage = _methodName + " - ScheduledJob process Initiated for Generartor shortfall calculation",
                            ExceptionCategoryID = (int)TrasGeneralExceptionEnum.SHORTFALL_CALCULATION_JOB
                        };
                        await _ancillaryActivityLogSvc.SaveTRASGeneralExecptionActivityLog(trasException);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError("Error in " + _methodName + " :: " + ex.StackTrace + " :: " + ex.Message);

                    //save into tras despatch exception table

                    TRASGeneralExceptionModel trasException = new TRASGeneralExceptionModel()
                    {
                        ExecTime = DateFunctionalities.GetPrintLogTime(),
                        DateID = dateId,
                        ExceptionType = $"ScheduledJob process {_methodName} failed for Generartor shortfall calculation",
                        ExceptionMessage = $"ScheduledJob process {_methodName} failed for Generartor shortfall calculation"
                                                + " - " + ex.Message,
                        ExceptionCategoryID = (int)TrasGeneralExceptionEnum.SHORTFALL_CALCULATION_JOB
                    };
                    await _ancillaryActivityLogSvc.SaveTRASGeneralExecptionActivityLog(trasException);
                }
            }
            _logger.LogInformation(UtilConstants.METHOD_EXIT + _methodName);
        }
    }
}
