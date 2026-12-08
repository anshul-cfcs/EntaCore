using Application.Interfaces;
using Application.Interfaces.Database;
using Domain.Exceptions;
using Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client.NativeInterop;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace Infrastructure.Services.Database
{
    public sealed class TenantDapperConnectionFactory : ITenantDapperConnectionFactory
    {
        private readonly CoreDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IEncryptionService _encryptionService;

        public TenantDapperConnectionFactory(CoreDbContext context, ICurrentUserService currentUser, IEncryptionService encryptionService)
        {
            _context = context;
            _currentUser = currentUser;
            _encryptionService = encryptionService;
        }
        public async Task<DbConnection> CreateConnectionAsync(CancellationToken cancellationToken = default)
        {
            var connectionString = await ResolveConnectionStringAsync(cancellationToken);
            return new SqlConnection(connectionString);
        }
        public async Task<TenantDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default)
        {
            var connectionString = await ResolveConnectionStringAsync(cancellationToken);
            var options = new DbContextOptionsBuilder<TenantDbContext>().UseSqlServer(connectionString).Options;

            return new TenantDbContext(options);
        }
        private async Task<string> ResolveConnectionStringAsync(CancellationToken cancellationToken)
        {
            if (_currentUser.GetUserLoginId() <= 0) throw new AppException("Sign in to access tenant data.", 401);

            var tenantId = _currentUser.GetTenantId();
            if (tenantId <= 0) throw new AppException("Tenant access is required.", 403);

            var tenantIsActive = await _context.TenantMasters.AnyAsync(x => x.TenantId == tenantId && x.IsActive && !x.IsDeleted, cancellationToken);

            if (!tenantIsActive) throw new AppException("Tenant access is unavailable.", 403);

            var configs = await _context.DbconfigurationMasters
                .AsNoTracking()
                .Where(x => x.TenantId == tenantId && x.IsActive && !x.IsDeleted)
                .Select(x => new { x.ServerName, x.Dbname, x.UserId, x.Pwd, x.ServerCertificate })
                .Take(2)
                .ToListAsync(cancellationToken);

            if (configs.Count != 1)
                throw new AppException("The tenant database is unavailable.", 503);

            var config = configs[0];
            if (string.IsNullOrWhiteSpace(config.ServerName) || string.IsNullOrWhiteSpace(config.Dbname) || string.IsNullOrWhiteSpace(config.UserId) || string.IsNullOrWhiteSpace(config.Pwd))
            {
                throw new AppException("The tenant database is unavailable.", 503);
            }

            return new SqlConnectionStringBuilder
            {
                DataSource = config.ServerName,
                InitialCatalog = config.Dbname,
                UserID = config.UserId,
                Password = _encryptionService.DecryptFromString(config.Pwd),
                Encrypt = true,
                TrustServerCertificate = config.ServerCertificate ?? false,
                PersistSecurityInfo = false
            }.ConnectionString;
        }
    }
}
