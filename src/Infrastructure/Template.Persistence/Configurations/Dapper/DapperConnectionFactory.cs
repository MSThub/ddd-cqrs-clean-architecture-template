using System.Data;
using Microsoft.Data.SqlClient;
using Template.Persistence.Infrastructures.PersistenceConfig;

namespace Template.Persistence.Configurations.Dapper;

public sealed class DapperConnectionFactory(IPersistenceConfig config)
{
    public IDbConnection CreateReadConnection()
        => new SqlConnection(config.ReadConnectionString);
}