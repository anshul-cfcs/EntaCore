using Application.DTOs;
using Application.Interfaces.Database;
using Dapper;
using Infrastructure.Data;
using Infrastructure.Helpers;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Infrastructure.Services
{
    public class DropdownDbService : IDropdownDbService
    {
        private readonly ITenantDapperConnectionFactory _connectionFactory;
        private readonly CoreDbContext _coreDbContext;

        public DropdownDbService(ITenantDapperConnectionFactory connectionFactory, CoreDbContext coreDbContext)
        {
            _connectionFactory = connectionFactory;
            _coreDbContext = coreDbContext;
        }

        public async Task<InitialDropdownResult> GetInitialDropdownAsync(CancellationToken cancellationToken)
        {
            await using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var command = new CommandDefinition(StoredProcudures.Dropdown.InitialDropdown, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            using var results = await connection.QueryMultipleAsync(command);

            // Read in the same order as the SELECT statements in InitialDropdown.
            return new InitialDropdownResult
            {
                Companies = (await results.ReadAsync<CompanyDropdownItem>()).AsList(),
                Plants = (await results.ReadAsync<PlantDropdownItem>()).AsList(),
                Departments = (await results.ReadAsync<DepartmentDropdownItem>()).AsList(),
                Designations = (await results.ReadAsync<DesignationDropdownItem>()).AsList(),
                DocumentCategories = (await results.ReadAsync<CategoryDropdownItem>()).AsList(),
                DocumentTypes = (await results.ReadAsync<DocTypeDropdownItem>()).AsList(),
                Priorities = (await results.ReadAsync<PriorityDropdownItem>()).AsList(),
                Countries = (await results.ReadAsync<CountryDropdownItem>()).AsList(),
                Roles = (await results.ReadAsync<RoleDropdownItem>()).AsList(),
                Statuses = (await results.ReadAsync<StatusDropdownItem>()).AsList(),
                DmsStatuses = (await results.ReadAsync<StatusDropdownItem>()).AsList(),
                CaseStatuses = (await results.ReadAsync<StatusDropdownItem>()).AsList(),
                ComplianceStatuses = (await results.ReadAsync<StatusDropdownItem>()).AsList(),
                TradingStatuses = (await results.ReadAsync<StatusDropdownItem>()).AsList(),
                BulkMailStatuses = (await results.ReadAsync<StatusDropdownItem>()).AsList(),
                WorkStatuses = (await results.ReadAsync<WorkStatusDropdownItem>()).AsList(),
                Zones = (await results.ReadAsync<ZoneDropdownItem>()).AsList()
            };
        }

        public async Task<IReadOnlyList<EmployeeTypeDropdownItem>> GetEmployeeTypeDDLAsync(CancellationToken cancellationToken)
        {
            await using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            const string sql = "SELECT TypeID, TypeName FROM dbo.EmployeeTypeMaster ORDER BY TypeName, TypeID;";
            var command = new CommandDefinition(sql, cancellationToken: cancellationToken);
            var items = await connection.QueryAsync<EmployeeTypeDropdownItem>(command);
            return items.AsList();
        }

        public async Task<IReadOnlyList<PlantDropdownItem>> GetPlantDDLAsync(int CompanyID, CancellationToken cancellationToken)
        {
            await using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var command = new CommandDefinition(StoredProcudures.Dropdown.ddlPlant, new { CompanyID }, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            var items = await connection.QueryAsync<PlantDropdownItem>(command);
            return items.AsList();
        }

        public async Task<IReadOnlyList<SubCatDropdownItem>> GetDocumentSubCategoryDDLAsync(int CategoryID, CancellationToken cancellationToken)
        {
            await using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var command = new CommandDefinition(StoredProcudures.Dropdown.ddlDocumentSubCategory, new { CategoryID }, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            var items = await connection.QueryAsync<SubCatDropdownItem>(command);
            return items.AsList();
        }

        public async Task<IReadOnlyList<SubCat2DropdownItem>> GetDocumentSubCategoryLevel2DDLAsync(int SubCatID, CancellationToken cancellationToken)
        {
            await using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var command = new CommandDefinition(StoredProcudures.Dropdown.ddlDocumentSubCategoryLevel2, new { SubCatID }, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            var items = await connection.QueryAsync<SubCat2DropdownItem>(command);
            return items.AsList();
        }

        public async Task<IReadOnlyList<CountryDropdownItem>> GetCoreCountryDDLAsync(CancellationToken cancellationToken)
        {
            return await _coreDbContext.CountryMasters.AsNoTracking()
                .Where(country => country.IsActive)
                .OrderBy(country => country.CountryName)
                .Select(country => new CountryDropdownItem
                {
                    CountryID = country.CountryId,
                    CountryName = country.CountryName
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<StateDropdownItem>> GetCoreStateDDLAsync(int countryId, CancellationToken cancellationToken)
        {
            return await _coreDbContext.StateMasters.AsNoTracking()
                .Where(state => state.CountryId == countryId && state.IsActive)
                .OrderBy(state => state.StateName)
                .Select(state => new StateDropdownItem
                {
                    StateID = state.StateId,
                    StateName = state.StateName
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<CurrencyDropdownItem>> GetCoreCurrencyDDLAsync(CancellationToken cancellationToken)
        {
            return await _coreDbContext.CurrencyMasters.AsNoTracking()
                .Where(currency => currency.IsActive == true)
                .OrderBy(currency => currency.CurrencyName)
                .ThenBy(currency => currency.CurrencyId)
                .Select(currency => new CurrencyDropdownItem
                {
                    CurrencyID = currency.CurrencyId,
                    CurrencyName = currency.CurrencyName
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<TenantDropdownItem>> GetCoreTenantDDLAsync(CancellationToken cancellationToken)
        {
            return await _coreDbContext.TenantMasters.AsNoTracking()
                .Where(tenant => !tenant.IsDeleted)
                .OrderBy(tenant => tenant.TenantName)
                .ThenBy(tenant => tenant.TenantId)
                .Select(tenant => new TenantDropdownItem
                {
                    TenantID = tenant.TenantId,
                    TenantName = tenant.TenantName,
                    TenantCode = tenant.TenantCode
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<TimeZoneDropdownItem>> GetCoreTimeZoneDDLAsync(CancellationToken cancellationToken)
        {
            return await _coreDbContext.TimeZoneMasters.AsNoTracking()
                .Where(timeZone => timeZone.IsActive)
                .OrderBy(timeZone => timeZone.DisplayName)
                .Select(timeZone => new TimeZoneDropdownItem
                {
                    TimeZoneID = timeZone.TimeZoneId,
                    TimeZoneName = timeZone.TimeZoneName,
                    DisplayName = timeZone.DisplayName,
                    UtcOffset = timeZone.UtcOffset
                })
                .ToListAsync(cancellationToken);
        }
    }
}
