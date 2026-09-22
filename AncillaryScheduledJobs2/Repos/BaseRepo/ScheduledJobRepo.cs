using Devart.Data.Oracle;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AncillaryScheduledJobs2.Repos.BaseRepo
{
    public class ScheduledJobRepo
    {
        protected readonly ILogger<ScheduledJobRepo> _logger;
        protected string _methodName;
        protected readonly IConfiguration _config;
        protected readonly string connectionStr;

        public ScheduledJobRepo(IConfiguration config, ILogger<ScheduledJobRepo> logger)
        {
            _config = config;
            _logger = logger;
            connectionStr = _config.GetConnectionString("NOARDB");
        }
        public OracleConnection getConnection()
        {
            OracleConnection connection = new OracleConnection(connectionStr);
            connection.Direct = true;
            connection.AutoCommit = false;
            return connection;
        }
    }
}
