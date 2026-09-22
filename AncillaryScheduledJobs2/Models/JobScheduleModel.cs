using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel;
using System.Threading.Tasks;

namespace AncillaryScheduledJobs2.Models
{
    public class JobScheduleModel
    {
        public Type JobType { get; set; }
        public string CronExpression { get; set; }
    }
    public class NoarBookKeepingMasterEventOneModel
    {
        public string Type { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public int AccountCode { get; set; }
        public string AccountName { get; set; }
        public string Remarks { get; set; }
        public decimal AmountCredit { get; set; }
        public decimal AmountDebit { get; set; }
        public int EventSequence { get; set; }
        public string EventCode { get; set; }
    }
    public class ISTSChargesReportViewModel
    {
        public int Id { get; set; }
        [Description("STATE_NAME")]
        public string Name { get; set; }

        [Description("NEW_PAYABLE_AMOUNT")]
        public double PayableAmount { get; set; }

        [Description("PAID_AMOUNT")]
        public double PaidAmount { get; set; }

        [Description("PAID_TDS")]
        public double PaidTds { get; set; }
    }
    public class SchedulerLogModel
    {
        public string JobName { get; set; }
        public DateTime StartTime { get; set; }
        public string EndTime { get; set; }
        public int Date { get; set; }
        public string Message { get; set; }
    }
    
}
