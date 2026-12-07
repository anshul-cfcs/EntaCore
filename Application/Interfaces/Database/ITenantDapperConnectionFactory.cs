using System.Data.Common;

namespace Application.Interfaces.Database
{
    public interface ITenantDapperConnectionFactory
    {
        Task<DbConnection> CreateConnectionAsync(CancellationToken cancellationToken = default);
    }
}
