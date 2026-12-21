using System.Data.Common;

namespace Application.Interfaces.Database
{
    public interface ITenantDapperConnectionFactory
    {
        Task<DbConnection> CreateConnectionAsync(CancellationToken cancellationToken = default);
        Task<DbConnection> CreateConnectionForTenantAsync(int tenantId, CancellationToken cancellationToken = default);
    }
}
