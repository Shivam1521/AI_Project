using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AncillaryScheduledJobs.Services
{
    using System;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using AncillaryScheduledJobs.Jobs;
    using Microsoft.Extensions.Hosting;
    using Quartz;
    using Quartz.Spi;

    public class QuartzHostedService : IHostedService
    {
        private readonly ISchedulerFactory _schedulerFactory;
        private readonly IJobFactory _jobFactory;
        private readonly IEnumerable<JobSchedule> _jobSchedules;

        public QuartzHostedService(
            ISchedulerFactory schedulerFactory,
            IJobFactory jobFactory,
            IEnumerable<JobSchedule> jobSchedules)
        {
            _schedulerFactory = schedulerFactory;
            _jobSchedules = jobSchedules;
            _jobFactory = jobFactory;
        }
        public IScheduler Scheduler { get; set; }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            Scheduler = await _schedulerFactory.GetScheduler(cancellationToken);
            Scheduler.JobFactory = _jobFactory;

            foreach (var jobSchedule in _jobSchedules)
            {
                var job = CreateJob(jobSchedule);
                await Scheduler.AddJob(job,true,cancellationToken);
                var triggers = CreateTrigger(jobSchedule,job);
                foreach (var trigger in triggers)
                {
                    await Scheduler.ScheduleJob( trigger, cancellationToken);
                }
            }

            await Scheduler.Start(cancellationToken);
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            await Scheduler?.Shutdown(cancellationToken);
        }

        private static IJobDetail CreateJob(JobSchedule schedule)
        {
            var jobType = schedule.JobType;
            return JobBuilder
                .Create(jobType)
                .WithIdentity(jobType.FullName,JobKey.DefaultGroup)
                .WithDescription(jobType.Name)
                .StoreDurably()
                .Build();
        }

        private static IEnumerable<ITrigger> CreateTrigger(JobSchedule schedule, IJobDetail job)
        {
            List<string> schedules = schedule.CronExpression.Split('~').ToList();
            foreach (var cronexp in schedules)
            {
                yield return TriggerBuilder
                    .Create()
                    .WithIdentity($"{schedule.JobType.FullName}.{cronexp}.trigger",job.Key.Group)
                    .WithCronSchedule(cronexp)
                    .WithDescription(cronexp)
                    .ForJob(job)
                    .Build();
            }
        }
    }
}
