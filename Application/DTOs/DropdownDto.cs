namespace Application.DTOs
{
    public class InitialDropdownResult
    {
        public IReadOnlyList<CompanyDropdownItem> Companies { get; init; } = [];
        public IReadOnlyList<PlantDropdownItem> Plants { get; init; } = [];
        public IReadOnlyList<DepartmentDropdownItem> Departments { get; init; } = [];
        public IReadOnlyList<DesignationDropdownItem> Designations { get; init; } = [];
        public IReadOnlyList<CategoryDropdownItem> DocumentCategories { get; init; } = [];
        public IReadOnlyList<DocTypeDropdownItem> DocumentTypes { get; init; } = [];
        public IReadOnlyList<PriorityDropdownItem> Priorities { get; init; } = [];
        public IReadOnlyList<CountryDropdownItem> Countries { get; init; } = [];
        public IReadOnlyList<RoleDropdownItem> Roles { get; init; } = [];
        public IReadOnlyList<StatusDropdownItem> Statuses { get; init; } = [];
        public IReadOnlyList<StatusDropdownItem> DmsStatuses { get; init; } = [];
        public IReadOnlyList<StatusDropdownItem> CaseStatuses { get; init; } = [];
        public IReadOnlyList<StatusDropdownItem> ComplianceStatuses { get; init; } = [];
        public IReadOnlyList<StatusDropdownItem> TradingStatuses { get; init; } = [];
        public IReadOnlyList<StatusDropdownItem> BulkMailStatuses { get; init; } = [];
        public IReadOnlyList<WorkStatusDropdownItem> WorkStatuses { get; init; } = [];
        public IReadOnlyList<ZoneDropdownItem> Zones { get; init; } = [];
    }

    public class CompanyDropdownItem
    {
        public int CompanyID { get; set; }
        public string CompanyName { get; set; } = string.Empty;
    }

    public class EmployeeTypeDropdownItem
    {
        public int TypeID { get; set; }
        public string TypeName { get; set; } = string.Empty;
    }

    public class PlantDropdownItem
    {
        public int PlantID { get; set; }
        public string PlantName { get; set; } = string.Empty;
    }

    public class DepartmentDropdownItem
    {
        public int DepartmentID { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
    }

    public class DesignationDropdownItem
    {
        public int DesignationID { get; set; }
        public string DesignationName { get; set; } = string.Empty;
    }

    public class CategoryDropdownItem
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }

    public class DocTypeDropdownItem
    {
        public int DocTypeID { get; set; }
        public string DocTypeName { get; set; } = string.Empty;
    }

    public class PriorityDropdownItem
    {
        public int PriorityID { get; set; }
        public string PriorityName { get; set; } = string.Empty;
    }

    public class CountryDropdownItem
    {
        public int CountryID { get; set; }
        public string CountryName { get; set; } = string.Empty;
    }

    public class RoleDropdownItem
    {
        public int RoleID { get; set; }
        public string RoleName { get; set; } = string.Empty;
    }

    public class CurrencyDropdownItem
    {
        public int CurrencyID { get; init; }
        public string? CurrencyName { get; init; }
    }

    public class TenantDropdownItem
    {
        public int TenantID { get; init; }
        public string TenantName { get; init; } = string.Empty;
        public string TenantCode { get; init; } = string.Empty;
    }

    public class StateDropdownItem
    {
        public int StateID { get; init; }
        public string StateName { get; init; } = string.Empty;
    }

    public class TimeZoneDropdownItem
    {
        public int TimeZoneID { get; init; }
        public string TimeZoneName { get; init; } = string.Empty;
        public string? DisplayName { get; init; }
        public string UtcOffset { get; init; } = string.Empty;
    }

    public class StatusDropdownItem
    {
        public int StatusID { get; set; }
        public string StatusName { get; set; } = string.Empty;
    }

    public class WorkStatusDropdownItem
    {
        public int WorkStatusID { get; set; }
        public string WorkStatusName { get; set; } = string.Empty;
    }

    public class ZoneDropdownItem
    {
        public int ZoneID { get; set; }
        public string ZoneName { get; set; } = string.Empty;
    }

    public class SubCatDropdownItem
    {
        public int SubCatID { get; set; }
        public string SubCatName { get; set; } = string.Empty;
    }

    public class SubCat2DropdownItem
    {
        public int SubCatID2 { get; set; }
        public string SubCatName2 { get; set; } = string.Empty;
    }
}
