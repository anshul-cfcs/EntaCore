namespace Application.Interfaces
{
    public interface ITenantFolderService
    {
        string EnsureTenantRoot(string TenantCode);
        string EnsureSubFolder(string TenantCode, string folderName);
        void EnsureDefaultTenantFolders(string TenantCode);
        string GetFileUrl(string TenantCode, string folderName, string fileName);
        Task<string?> UploadTenantFileAsync(string? base64File, string TenantCode, string folderName, string[] allowedExtensions, double maxFileSizeInMb);

        void EnsureDefaultDMSFolders(string tenantCode);
        string EnsureDMSSubFolder(string tenantCode, string folderName);
    }
}
