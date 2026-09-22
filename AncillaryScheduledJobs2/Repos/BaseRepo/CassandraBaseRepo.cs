using Cassandra;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NOAR.INFRA.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AncillaryScheduledJobs2.Repos.BaseRepo
{
    public class CassandraBaseRepo
    {
        protected readonly Cluster _cassandraCluster;
        protected readonly Cluster _cassandraClusterTest;
        protected readonly IConfiguration _config;
        protected readonly ILogger<CassandraBaseRepo> _logger;

        public CassandraBaseRepo(IConfiguration config, ILogger<CassandraBaseRepo> logger)
        {
            _config = config;
            _logger = logger;
            //_cassandraCluster = Cluster.Builder().AddContactPoints(_config.GetConnectionString(UtilConstants.CASSANDRA_HOST)).Build();
            var connectionStrings = _config.GetConnectionString(UtilConstants.CASSANDRA_HOST).Split(",").ToArray();
            _cassandraCluster = Cluster.Builder().AddContactPoints(connectionStrings).Build();

            var connectionStringsTest = _config.GetConnectionString(UtilConstants.CASSANDRA_HOST_TEST).Split(",").ToArray();
            _cassandraClusterTest = Cluster.Builder().AddContactPoints(connectionStringsTest).Build();

        }

        public ISession getSession()
        {
            return _cassandraCluster.Connect(_config.GetConnectionString(UtilConstants.CASSANDRA_KEYSPACE));
        }

        public ISession getSessionTest()
        {
            return _cassandraClusterTest.Connect(_config.GetConnectionString(UtilConstants.CASSANDRA_KEYSPACE_TEST));
        }
    }
}
