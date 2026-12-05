using Application.Interfaces;
using Domain.CommonModels;
using Domain.Exceptions;
using System.Text.RegularExpressions;

namespace Infrastructure.Services
{
    public class TenantFolderService : ITenantFolderService
    {
        private readonly string _rootPath;
        private readonly IFileStorageService _fileStorageService;
        private const string RootFolder = "UploadedFiles";
        public TenantFolderService(IFileStorageService fileStorageService)
        {
            _rootPath = Directory.GetCurrentDirectory();
            _fileStorageService = fileStorageService;
        }
        public string EnsureTenantRoot(string TenantCode)
        {
            if (string.IsNullOrWhiteSpace(TenantCode))
                throw new AppException("Tenant code is required.");

            var safeCode = Sanitize(TenantCode);

            var path = Path.Combine(_rootPath, RootFolder, safeCode);

            CreateIfNotExists(path);

            return path;
        }
        public string EnsureSubFolder(string TenantCode, string folderName)
        {
            if (string.IsNullOrWhiteSpace(folderName))
                throw new AppException("Folder name is required.");

            var TenantRoot = EnsureTenantRoot(TenantCode);
            var safeFolderName = Sanitize(folderName);

            var path = Path.Combine(TenantRoot, safeFolderName);

            CreateIfNotExists(path);

            return path;
        }
        public void EnsureDefaultTenantFolders(string TenantCode)
        {
            EnsureTenantRoot(TenantCode);

            foreach (var folderName in TenantFolderNames.All)
            {
                EnsureSubFolder(TenantCode, folderName);
            }
        }
        public string GetFileUrl(string TenantCode, string folderName, string fileName)
        {
            if (string.IsNullOrWhiteSpace(TenantCode))
                throw new AppException("Tenant code is required.");

            if (string.IsNullOrWhiteSpace(folderName))
                throw new AppException("Folder name is required.");

            if (string.IsNullOrWhiteSpace(fileName))
                throw new AppException("File name is required.");

            var safeCode = Sanitize(TenantCode);
            var safeFolderName = Sanitize(folderName);

            return $"/{RootFolder}/{safeCode}/{safeFolderName}/{fileName}";
        }
        private static void CreateIfNotExists(string path)
        {
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);
        }
        private static string Sanitize(string input)
        {
            var cleaned = Regex.Replace(input.Trim().ToUpperInvariant(), @"[^A-Z0-9]", "");

            return string.IsNullOrWhiteSpace(cleaned) ? "DEFAULT" : cleaned;
        }
        public async Task<string?> UploadTenantFileAsync(string? base64File, string TenantCode, string folderName, string[] allowedExtensions, double maxFileSizeInMb)
        {
            if (string.IsNullOrWhiteSpace(base64File)) return null;

            var folderPath = EnsureSubFolder(TenantCode, folderName);

            var fileName = await _fileStorageService.UploadBase64FileAsync(base64File, folderPath, allowedExtensions, maxFileSizeInMb);

            return string.IsNullOrWhiteSpace(fileName) ? null : GetFileUrl(TenantCode, folderName, fileName);
        }


        //================ DMS Folders ===========================
        public void EnsureDefaultDMSFolders(string tenantCode)
        {
            foreach (var folderName in DMSFolderNames.All)
                EnsureDMSSubFolder(tenantCode, folderName);
        }
        public string EnsureDMSSubFolder(string tenantCode, string folderName)
        {
            if (!DMSFolderNames.All.Contains(folderName))
                throw new AppException("Invalid DMS folder.");

            var DMSRoot = EnsureSubFolder(tenantCode, TenantFolderNames.DMS);
            var folderPath = Path.Combine(DMSRoot, Sanitize(folderName));

            Directory.CreateDirectory(folderPath);
            return folderPath;
        }
    }
}
