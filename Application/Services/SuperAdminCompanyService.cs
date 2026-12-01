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
    public class SuperAdminCompanyService : ISuperAdminCompanyService
    {
        private readonly ISuperAdminCompanyDbService _dbService;
        private readonly ICurrentUserService _currentUserService;
        private readonly IAuthenticateDbService _authenticateDbService;
        private readonly IAccountMailService _accountMailService;
        public SuperAdminCompanyService(ISuperAdminCompanyDbService dbService, ICurrentUserService currentUserService, IAuthenticateDbService authenticateDbService, IAccountMailService accountMailService)
        {
            _dbService = dbService;
            _currentUserService = currentUserService;
            _authenticateDbService = authenticateDbService;
            _accountMailService = accountMailService;
        }

        //-------------------------------------------- Company ------------------------------------------------ 
        public async Task<PagingMeta> GetCompanyListAsync(CompanyFilters filter)
        {
            filter.PageNo = Math.Max(filter.PageNo, 1);
            filter.PageSize = filter.PageSize > 0 ? filter.PageSize : 10;

            if (filter.Active is not (0 or 1 or 2)) throw new AppException("Invalid active filter.");

            var result = await _dbService.GetCompanyListAsync(filter);

            return new PagingMeta(new Meta(1, result.Items.Count > 0 ? "Success" : "Data Not Found"), new data(filter.PageNo, result.TotalCount, result.NextPageAvailable, result.Items));
        }
        public async Task<ResponseJson> GetCompanyDetailAsync(int companyID)
        {
            if (companyID <= 0) throw new AppException("Invalid CompanyID.");

            var result = await _dbService.GetCompanyDetailAsync(companyID);

            if (result == null) throw new AppException("Company not found.");
            return new ResponseJson(new Meta(1, "Success"), result);
        }
        public async Task<ResponseJson> CreateCompanyAsync(CompanyInsUpdtRequest request)
        {
            ValidateCommon(request);
            ValidateCreate(request);

            var createdByUserLoginId = _currentUserService.GetUserLoginId();
            if (createdByUserLoginId <= 0) throw new AppException("Invalid login user.");

            var companyId = await _dbService.CreateCompanyAsync(request, createdByUserLoginId);

            return new ResponseJson(new Meta(1, "Company created successfully"), new { CompanyID = companyId });
        }
        public async Task<ResponseJson> UpdateCompanyAsync(CompanyInsUpdtRequest request)
        {
            ValidateCommon(request);

            var updatedByUserLoginId = _currentUserService.GetUserLoginId();
            if (updatedByUserLoginId <= 0) throw new AppException("Invalid login user.");

            var companyId = await _dbService.UpdateCompanyAsync(request, updatedByUserLoginId);

            return new ResponseJson(new Meta(1, "Company Updated successfully"), new { CompanyID = companyId });
        }
        private static void ValidateCommon(CompanyInsUpdtRequest request)
        {
            if (request == null) throw new AppException("Request cannot be null.");

            if (request.Company == null) throw new AppException("Company information is required.");

            if (string.IsNullOrWhiteSpace(request.Company.CompanyName)) throw new AppException("Company name is required.");

            if (!string.IsNullOrWhiteSpace(request.Company.MailId) && !request.Company.MailId.Contains("@")) throw new AppException("Invalid company email.");

            if (request.Company.FinancialYearStartMonth is < 1 or > 12)
                throw new AppException("Financial year start month must be between 1 and 12.");

            if (request.Company.CompanyValidFrom.HasValue &&
                request.Company.CompanyValidUpto.HasValue &&
                request.Company.CompanyValidUpto.Value < request.Company.CompanyValidFrom.Value)
                throw new AppException("Company valid upto date must be greater than or equal to valid from date.");

            if (request.Subscription != null)
            {
                if (request.Subscription.SubscriptionPlanId <= 0) throw new AppException("Subscription plan is required.");

                if (request.Subscription.SubscriptionStartDate == default) throw new AppException("Subscription start date is required.");
            }
        }
        private static void ValidateCreate(CompanyInsUpdtRequest request)
        {
            if (request.Subscription == null) throw new AppException("Subscription information is required.");
        }

        //-------------------------------------------- Company Admin ------------------------------------------- 
        public async Task<ResponseJson> AdminInsUpdtAsync(AdminInsUpdtRequestDto request)
        {
            ValidateAdminInsUpdt(request);

            if (_currentUserService.GetRoleId() != (int)LoginType.SuperAdmin) throw new AppException("You are not authorized to access this.", 403);

            var loginUserID = _currentUserService.GetUserLoginId();
            if (loginUserID <= 0) throw new AppException("Invalid login user.");

            var isCreate = request.UserID == 0;
            var result = await _dbService.AdminInsUpdtAsync(request, loginUserID);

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
            filter.PageNo = Math.Max(filter.PageNo, 1);
            filter.PageSize = filter.PageSize > 0 ? filter.PageSize : 10;

            if (filter.Active is not (0 or 1 or 2)) throw new AppException("Invalid active filter.");

            var result = filter.CompanyId <= 0 ? new PagedResult<AdminListDto>() : await _dbService.GetAdminListAsync(filter);

            var arr = new JsonArray();
            foreach (var item in result.Items)
            {
                arr.Add(item);
            }

            return new PagingMeta(new Meta(1, result.Items.Any() ? "Success" : "Data Not Found"), new data(filter.PageNo, result.TotalCount, result.NextPageAvailable, arr));
        }
        public async Task<ResponseJson> AdminDetailAsync(int adminID)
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
            if (request.CompanyId <= 0) throw new AppException("Invalid company id.");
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

            var result = await _dbService.GetMailConfigListAsync(request.CompanyId);

            return new ResponseJson(new Meta(1, result.Any() ? "Success" : "Data Not Found"), result);
        }

        public async Task<ResponseJson> MailConfigDetailAsync(int mailConfigId)
        {
            if (_currentUserService.GetRoleId() != (int)LoginType.SuperAdmin)
                throw new AppException("You are not authorized to access this.", 403);

            if (mailConfigId <= 0) throw new AppException("Invalid ConfigID.");

            var result = await _dbService.GetMailConfigDetailAsync(mailConfigId);

            if (result == null) throw new AppException("Configuration not found.");
            return new ResponseJson(new Meta(1, "Success"), result);
        }
        private static void ValidateMailConfig(MailConfigInsUpdRequest request)
        {
            if (request.CompanyId <= 0) throw new AppException("Invalid company id.");
            if (string.IsNullOrWhiteSpace(request.SenderMailId)) throw new AppException("Sender mail id is required.");
            if (!request.SenderMailId.Contains("@")) throw new AppException("Invalid sender mail id.");
            if (string.IsNullOrWhiteSpace(request.SenderPasswordHash)) throw new AppException("Sender password is required.");
            if (string.IsNullOrWhiteSpace(request.Smtpserver)) throw new AppException("SMTP server is required.");
            if (request.Smtpport <= 0) throw new AppException("SMTP port is required.");
            if (string.IsNullOrWhiteSpace(request.FromMailId)) throw new AppException("From mail id is required.");
            if (!request.FromMailId.Contains("@")) throw new AppException("Invalid from mail id.");
            if (string.IsNullOrWhiteSpace(request.FromName)) throw new AppException("From name is required.");
        }
    }
}
