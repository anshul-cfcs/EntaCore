using Application.Interfaces;
using Domain.Enums;
using Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Infrastructure.Services.Security
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

        public long GetUserLoginId() => long.TryParse(User?.FindFirst("UserLoginID")?.Value, out var value) ? value : 0;

        public Guid GetEmployeeId() => Guid.TryParse(User?.FindFirst("EmployeeID")?.Value, out var value) ? value : Guid.Empty;

        public int GetTenantId() => int.TryParse(User?.FindFirst("TenantID")?.Value, out var value) ? value : 0;
        public string GetTenantCode() => User?.FindFirst("TenantCode")?.Value ?? string.Empty;

        public int? GetBranchId() => int.TryParse(User?.FindFirst("BranchID")?.Value, out var value) ? value : null;
        public int? GetZoneId() => int.TryParse(User?.FindFirst("ZoneID")?.Value, out var value) ? value : null;

        public int GetRoleId() => int.TryParse(User?.FindFirst("RoleID")?.Value, out var value) ? value : 0;

        public string? GetRoleCode() => User?.FindFirst("RoleCode")?.Value;

        public string? GetUserName() => User?.FindFirst("unique_name")?.Value ?? User?.FindFirst("upn")?.Value;
        public string? GetAuthCode()
        {
            return User?.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
        }

        public int GetAllowedTenantId(int requestedTenantId)
        {
            var loginUserRole = GetRoleId();

            if (loginUserRole == (int)LoginType.SuperAdmin) return requestedTenantId;
            var loginTenantId = GetTenantId();
            if (loginTenantId <= 0) throw new AppException("Tenant not found for user.");
            if (loginTenantId != requestedTenantId) throw new AppException("You are not authorized to access this.", StatusCodes.Status403Forbidden);
            return loginTenantId;
        }
    }
}
