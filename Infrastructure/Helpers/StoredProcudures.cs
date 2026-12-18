using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Helpers
{
    public static class StoredProcudures
    {
        public static class SuperAdmin
        {
            public const string GetTenantList = "dbo.TenantList";
            public const string GetTenantDetail = "dbo.TenantDetail";
            public const string TenantInsUpdt = "dbo.TenantInsUpdt";

            public const string AdminList = "dbo.AdminList";
            public const string AdminInsUpdt = "dbo.AdminInsUpdt";
            public const string AdminDetail = "dbo.AdminDetail";

            public const string MailConfigList = "dbo.MailConfigList";
            public const string MailConfigDetail = "dbo.MailConfigDetail";
            public const string MailConfigInsUpdt = "dbo.MailConfigInsUpdt";
            public const string TenantDelete = "dbo.TenantDelete";
            public const string AdminDelete = "dbo.AdminDelete";
            public const string MailConfigDelete = "dbo.MailConfigDelete";
        }
        public static class Account
        {
            public const string UserLoginCheck = "dbo.UserLoginCheck";
            public const string UserLoginOTPCheck = "dbo.UserLoginOTPCheck";
            public const string UserForgotPassword = "dbo.UserForgotPassword";
            public const string UserResetPassword = "dbo.UserResetPassword";
            public const string UserPasswordUpdate = "dbo.UserPasswordUpdate";
            public const string LoginOTPRegenerate = "dbo.LoginOTPRegenerate";
            public const string GenerateSetPasswordLink = "dbo.UserGenerateSetPasswordLink";
        }
        public static class Document
        {
            public const string DocumentList = "dbo.DocumentList";
            public const string DocumentDetail = "dbo.DocumentDetail";
            public const string DocumentInsUpdt = "dbo.DocumentInsUpdt";

            public const string DocumentAccessLogUpdt = "dbo.DocumentAccessLogUpdt";
            public const string DocumentAccessLogList = "dbo.DocumentAccessLogList";
            public const string DocumentUpdateLogList = "dbo.DocumentUpdateLogList";

            public const string ImprovementList = "dbo.ImprovementList";
            public const string ImprovementDetail = "dbo.ImprovementDetail";
            public const string ImprovementInsUpdt = "dbo.ImprovementInsUpdt";
        }
        public static class Dropdown
        {
            public const string InitialDropdown = "dbo.InitialDropdown";
            public const string ddlPlant = "dbo.ddlPlant";
            public const string ddlDocumentSubCategory = "dbo.ddlDocumentSubCategory";
            public const string ddlDocumentSubCategoryLevel2 = "dbo.ddlDocumentSubCategoryLevel2";
        }
        public static class Master
        {
            public const string UserList = "dbo.UserList";
            public const string UserInsUpdt = "dbo.UserInsUpdt";
            public const string UserDetail = "dbo.UserDetail";
            public const string UserDelete = "dbo.UserDelete";

            public const string CompanyList = "dbo.CompanyList";
            public const string CompanyInsUpdt = "dbo.CompanyInsUpdt";
            public const string CompanyDetail = "dbo.CompanyDetail";
            public const string CompanyDelete = "dbo.CompanyDelete";

            public const string PlantList = "dbo.PlantList";
            public const string PlantInsUpdt = "dbo.PlantInsUpdt";
            public const string PlantDetail = "dbo.PlantDetail";
            public const string PlantDelete = "dbo.PlantDelete";

            public const string DepartmentList = "dbo.DepartmentList";
            public const string DepartmentInsUpdt = "dbo.DepartmentInsUpdt";
            public const string DepartmentDetail = "dbo.DepartmentDetail";
            public const string DepartmentDelete = "dbo.DepartmentDelete";

            public const string DesignationList = "dbo.DesignationList";
            public const string DesignationInsUpdt = "dbo.DesignationInsUpdt";
            public const string DesignationDetail = "dbo.DesignationDetail";
            public const string DesignationDelete = "dbo.DesignationDelete";

            public const string DocumentTypeList = "dbo.DocumentTypeList";
            public const string DocumentTypeInsUpdt = "dbo.DocumentTypeInsUpdt";
            public const string DocumentTypeDetail = "dbo.DocumentTypeDetail";
            public const string DocumentTypeDelete = "dbo.DocumentTypeDelete";

            public const string DocumentCategoryList = "dbo.DocumentCategoryList";
            public const string DocumentCategoryInsUpdt = "dbo.DocumentCategoryInsUpdt";
            public const string DocumentCategoryDetail = "dbo.DocumentCategoryDetail";
            public const string DocumentCategoryDelete = "dbo.DocumentCategoryDelete";

            public const string DocumentSubCategoryList = "dbo.DocumentSubCategoryList";
            public const string DocumentSubCategoryInsUpdt = "dbo.DocumentSubCategoryInsUpdt";
            public const string DocumentSubCategoryDetail = "dbo.DocumentSubCategoryDetail";
            public const string DocumentSubCategoryDelete = "dbo.DocumentSubCategoryDelete";

            public const string DocumentSubCategoryLevel2List = "dbo.DocumentSubCategoryLevel2List";
            public const string DocumentSubCategoryLevel2InsUpdt = "dbo.DocumentSubCategoryLevel2InsUpdt";
            public const string DocumentSubCategoryLevel2Detail = "dbo.DocumentSubCategoryLevel2Detail";
            public const string DocumentSubCategoryLevel2Delete = "dbo.DocumentSubCategoryLevel2Delete";

            public const string PriorityList = "dbo.PriorityList";
            public const string PriorityInsUpdt = "dbo.PriorityInsUpdt";
            public const string PriorityDetail = "dbo.PriorityDetail";
            public const string PriorityDelete = "dbo.PriorityDelete";
        }
    }
}
