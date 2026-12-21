using Application.DTOs;
using Application.Interfaces;
using Application.Interfaces.Database;
using Domain.CommonModels;
using Domain.Enums;
using Domain.Exceptions;
using Microsoft.AspNetCore.Authentication;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;
using System.Text.Json.Nodes;

namespace Application.Services
{
    public class SuperAdminTenantService : ISuperAdminTenantService
    {
        private readonly ISuperAdminTenantDbService _dbService;
        private readonly ICurrentUserService _currentUserService;
        private readonly IAuthenticateDbService _authenticateDbService;
        private readonly IAccountMailService _accountMailService;
        public SuperAdminTenantService(ISuperAdminTenantDbService dbService, ICurrentUserService currentUserService, IAuthenticateDbService authenticateDbService, IAccountMailService accountMailService)
        {
            _dbService = dbService;
            _currentUserService = currentUserService;
            _authenticateDbService = authenticateDbService;
            _accountMailService = accountMailService;
        }

        //-------------------------------------------- Tenant ------------------------------------------------ 
        public async Task<PagingMeta> GetTenantListAsync(TenantFilters filter)
        {
            RequireSuperAdmin();

            (filter.PageNo, filter.PageSize) = ListPagination.Normalize(filter.PageNo, filter.PageSize);

            if (filter.Active is not (0 or 1 or 2)) throw new AppException("Invalid active filter.");

            var result = await _dbService.GetTenantListAsync(filter);

            return new PagingMeta(new Meta(1, result.Items.Count > 0 ? "Success" : "Data Not Found"), new data(filter.PageNo, result.TotalCount, result.NextPageAvailable, result.Items));
        }
        public async Task<ResponseJson> GetTenantDetailAsync(int TenantID)
        {
            RequireSuperAdmin();

            if (TenantID <= 0) throw new AppException("Invalid TenantID.");

            var result = await _dbService.GetTenantDetailAsync(TenantID);

            if (result == null) throw new AppException("Tenant not found.");
            return new ResponseJson(new Meta(1, "Success"), result);
        }
        public async Task<ResponseJson> CreateTenantAsync(TenantInsUpdtRequest request)
        {
            RequireSuperAdmin();

            ValidateCommon(request);

            var createdByUserLoginId = _currentUserService.GetUserLoginId();
            if (createdByUserLoginId <= 0) throw new AppException("Invalid login user.");

            var TenantId = await _dbService.CreateTenantAsync(request, createdByUserLoginId);

            return new ResponseJson(new Meta(1, "Tenant created successfully"), new { TenantID = TenantId });
        }
        public async Task<ResponseJson> UpdateTenantAsync(TenantInsUpdtRequest request)
        {
            RequireSuperAdmin();

            ValidateCommon(request);

            var updatedByUserLoginId = _currentUserService.GetUserLoginId();
            if (updatedByUserLoginId <= 0) throw new AppException("Invalid login user.");

            var TenantId = await _dbService.UpdateTenantAsync(request, updatedByUserLoginId);

            return new ResponseJson(new Meta(1, "Tenant Updated successfully"), new { TenantID = TenantId });
        }

        public Task<ResponseJson> DeleteTenantAsync(int tenantId) =>
            DeleteAsync(tenantId > 0, actor => _dbService.DeleteTenantAsync(tenantId, actor), "Tenant");

        public Task<ResponseJson> DeleteAdminAsync(long userLoginId) =>
            DeleteAsync(userLoginId > 0, actor => _dbService.DeleteAdminAsync(userLoginId, actor), "Tenant admin");

        public Task<ResponseJson> DeleteMailConfigAsync(Guid mailConfigurationId) =>
            DeleteAsync(mailConfigurationId != Guid.Empty, actor => _dbService.DeleteMailConfigAsync(mailConfigurationId, actor), "Mail configuration");

        private async Task<ResponseJson> DeleteAsync(bool validId, Func<long, Task<bool>> delete, string entityName)
        {
            RequireSuperAdmin();
            if (!validId)
                throw new AppException($"Invalid {entityName.ToLowerInvariant()} ID.");

            var loginUserId = _currentUserService.GetUserLoginId();
            if (loginUserId <= 0)
                throw new AppException("Invalid login user.", 401);

            if (!await delete(loginUserId))
                throw new AppException($"{entityName} could not be deleted.", 409);

            return new ResponseJson(new Meta(1, $"{entityName} deleted successfully."));
        }

        private void RequireSuperAdmin()
        {
            if (_currentUserService.GetRoleId() != (int)LoginType.SuperAdmin)
                throw new AppException("You are not authorized to access this.", 403);
        }

        private static void ValidateCommon(TenantInsUpdtRequest request)
        {
            if (request == null) throw new AppException("Request cannot be null.");

            if (request.Tenant == null) throw new AppException("Tenant information is required.");

            if (string.IsNullOrWhiteSpace(request.Tenant.TenantName)) throw new AppException("Tenant name is required.");

            if (!string.IsNullOrWhiteSpace(request.Tenant.MailId) && !request.Tenant.MailId.Contains("@")) throw new AppException("Invalid Tenant email.");

            if (request.Tenant.FinancialYearStartMonth is < 1 or > 12)
                throw new AppException("Financial year start month must be between 1 and 12.");

            if (request.Tenant.TenantValidFrom.HasValue &&
                request.Tenant.TenantValidUpto.HasValue &&
                request.Tenant.TenantValidUpto.Value < request.Tenant.TenantValidFrom.Value)
                throw new AppException("Tenant valid upto date must be greater than or equal to valid from date.");

        }

        //-------------------------------------------- Tenant Admin ------------------------------------------- 
        public async Task<ResponseJson> AdminInsUpdtAsync(AdminInsUpdtRequestDto request)
        {
            ValidateAdminInsUpdt(request);

            if (_currentUserService.GetRoleId() != (int)LoginType.SuperAdmin) throw new AppException("You are not authorized to access this.", 403);

            var loginUserID = _currentUserService.GetUserLoginId();
            if (loginUserID <= 0) throw new AppException("Invalid login user.");

            var isCreate = request.UserID == 0;
            var loginEmployeeId = _currentUserService.GetEmployeeId();
            if (loginEmployeeId == Guid.Empty) throw new AppException("Invalid employee identity.", 401);

            var result = await _dbService.AdminInsUpdtAsync(request, loginUserID, loginEmployeeId);

            if (request.SendSetPasswordLinkOnEmail)
            {
                var mailData = await _authenticateDbService.GenerateSetPasswordLinkAsync(request.UserName.Trim(), loginUserID);
                if (mailData != null)
                {
                    await _accountMailService.SendForgotPasswordOtpAsync(mailData);
                }
            }

            return new ResponseJson(new Meta(1, isCreate ? "Admin created successfully" : "Admin updated successfully"), result);
        }
        public async Task<PagingMeta> AdminListAsync(AdminListFilterDto filter)
        {
            if (_currentUserService.GetRoleId() != (int)LoginType.SuperAdmin) throw new AppException("You are not authorized to access this.", 403);

            filter ??= new AdminListFilterDto();
            (filter.PageNo, filter.PageSize) = ListPagination.Normalize(filter.PageNo, filter.PageSize);

            if (filter.Active is not (0 or 1 or 2)) throw new AppException("Invalid active filter.");

            var result = await _dbService.GetAdminListAsync(filter);

            var arr = new JsonArray();
            foreach (var item in result.Items)
            {
                arr.Add(item);
            }

            return new PagingMeta(new Meta(1, result.Items.Any() ? "Success" : "Data Not Found"), new data(filter.PageNo, result.TotalCount, result.NextPageAvailable, arr));
        }
        public async Task<ResponseJson> AdminDetailAsync(long adminID)
        {
            if (_currentUserService.GetRoleId() != (int)LoginType.SuperAdmin)
                throw new AppException("You are not authorized to access this.", 403);

            if (adminID <= 0) throw new AppException("Invalid AdminID.");

            var result = await _dbService.GetAdminDetailAsync(adminID);

            if (result == null) throw new AppException("Admin not found.");
            return new ResponseJson(new Meta(1, "Success"), result);
        }
        private static void ValidateAdminInsUpdt(AdminInsUpdtRequestDto request)
        {
            if (request == null) throw new AppException("Request cannot be null.");
            if (request.TenantId <= 0) throw new AppException("Invalid Tenant id.");
            if (string.IsNullOrWhiteSpace(request.FirstName)) throw new AppException("First name is required.");
            if (string.IsNullOrWhiteSpace(request.EmailId)) throw new AppException("Email id is required.");
            if (!request.EmailId.Contains("@")) throw new AppException("Invalid email id.");
            if (string.IsNullOrWhiteSpace(request.UserName)) throw new AppException("User name is required.");

            if (request.SendSetPasswordLinkOnEmail && !request.EmailId.Contains("@"))
                throw new AppException("Valid email id is required to send set password link.");
        }


        //-------------------------------------------- Mail Configuration --------------------------------------
        public async Task<ResponseJson> MailConfigInsUpdtAsync(MailConfigInsUpdRequest request)
        {
            ValidateMailConfig(request);

            if (_currentUserService.GetRoleId() != (int)LoginType.SuperAdmin)
                throw new AppException("You are not authorized to access this.", 403);

            var loginUserID = _currentUserService.GetUserLoginId();
            if (loginUserID <= 0) throw new AppException("Invalid login user.");

            var isCreate = request.MailConfigurationId == Guid.Empty;
            var result = await _dbService.MailConfigInsUpdtAsync(request, loginUserID);

            return new ResponseJson(new Meta(1, isCreate ? "Mail Config created successfully" : "Mail Config updated successfully"), result);
        }

        public async Task<ResponseJson> MailConfigListAsync(MailConfigListRequest request)
        {
            if (_currentUserService.GetRoleId() != (int)LoginType.SuperAdmin)
                throw new AppException("You are not authorized to access this.", 403);

            var result = await _dbService.GetMailConfigListAsync(request.TenantId);

            return new ResponseJson(new Meta(1, result.Any() ? "Success" : "Data Not Found"), result);
        }

        public async Task<ResponseJson> MailConfigDetailAsync(Guid mailConfigId)
        {
            if (_currentUserService.GetRoleId() != (int)LoginType.SuperAdmin)
                throw new AppException("You are not authorized to access this.", 403);

            if (mailConfigId == Guid.Empty) throw new AppException("Invalid ConfigID.");

            var result = await _dbService.GetMailConfigDetailAsync(mailConfigId);

            if (result == null) throw new AppException("Configuration not found.");
            return new ResponseJson(new Meta(1, "Success"), result);
        }
        private static void ValidateMailConfig(MailConfigInsUpdRequest request)
        {
            if (request.TenantId <= 0) throw new AppException("Invalid Tenant id.");
            if (string.IsNullOrWhiteSpace(request.SenderMailId)) throw new AppException("Sender mail id is required.");
            //if (!request.SenderMailId.Contains("@")) throw new AppException("Invalid sender mail id.");
            if (string.IsNullOrWhiteSpace(request.SenderPasswordHash)) throw new AppException("Sender password is required.");
            if (string.IsNullOrWhiteSpace(request.Smtpserver)) throw new AppException("SMTP server is required.");
            if (request.Smtpport <= 0) throw new AppException("SMTP port is required.");
            if (string.IsNullOrWhiteSpace(request.FromMailId)) throw new AppException("From mail id is required.");
            if (!request.FromMailId.Contains("@")) throw new AppException("Invalid from mail id.");
            if (string.IsNullOrWhiteSpace(request.FromName)) throw new AppException("From name is required.");
        }
    }
}
