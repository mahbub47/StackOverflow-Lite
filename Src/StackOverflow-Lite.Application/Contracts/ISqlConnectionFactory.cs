using System.Data;

namespace StackOverflow_Lite.Application.Contracts;

public interface ISqlConnectionFactory
{
    IDbConnection CreateConnection();
}
