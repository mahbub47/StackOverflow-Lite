using Microsoft.Extensions.Configuration;
using Npgsql;
using StackOverflow_Lite.Application.Contracts;
using System.Data;

namespace StackOverflow_Lite.Infrastructure.Dapper;

public class SqlConnectionFactory(IConfiguration configuration) : ISqlConnectionFactory
{
    public IDbConnection CreateConnection()
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        return new NpgsqlConnection(connectionString);
    }
}
