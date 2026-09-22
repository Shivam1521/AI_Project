using Devart.Data.Oracle;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AncillaryDataSyncConsumerAPI.Repositories.BaseRepo
{
    /**
    * Date             Author              PBI         Description
    * ------------------------------------------------------------------------------------------------------------------------------------
    * 30-11-2020        Suvajit D.                   Added base repo for ExternalServicesConsumer 
    */
    public class AncillaryDataPullServicesBaseRepo
    {
        protected readonly ILogger<AncillaryDataPullServicesBaseRepo> _logger;
        protected string _methodName;
        protected readonly IConfiguration _config;
        protected readonly string connectionStr;

        public AncillaryDataPullServicesBaseRepo(IConfiguration config, ILogger<AncillaryDataPullServicesBaseRepo> logger)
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
