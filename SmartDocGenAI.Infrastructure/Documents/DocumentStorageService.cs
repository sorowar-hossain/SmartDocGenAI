using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;
using SmartDocGenAI.Application.Abstractions;
using SmartDocGenAI.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;


namespace SmartDocGenAI.Infrastructure.Documents
{
    public class DocumentStorageService : IDocumentStorageService
    {
        private readonly DocumentStorageOptions options;
        private readonly IWebHostEnvironment environment;

        public DocumentStorageService(
            IOptions<DocumentStorageOptions> options,
            IWebHostEnvironment environment)
        {
            this.options = options.Value;
            this.environment = environment;
        }

        // =====================================================
        // SAVE DOCUMENT
        // =====================================================

        public async Task<string> SaveAsync(
            SavedDocumentDto document,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(document);

            if (string.IsNullOrWhiteSpace(document.DocumentType))
                throw new ArgumentException("Document type is required.");

            if (string.IsNullOrWhiteSpace(document.ProjectName))
                throw new ArgumentException("Project name is required.");

            if (string.IsNullOrWhiteSpace(document.Content))
                throw new ArgumentException("Document content is required.");

            var rootPath = GetRootPath();

            // Create document-type folder
            var folderName = SanitizeName(document.DocumentType);

            var folderPath = Path.Combine(rootPath, folderName);

            Directory.CreateDirectory(folderPath);

            // Generate unique filename
            var projectName = SanitizeName(document.ProjectName);

            document.Id = Guid.NewGuid().ToString("N");
            document.CreatedDate = DateTime.UtcNow;

            var customFileName = string.IsNullOrWhiteSpace(document.CustomFileName)
                                ? projectName
                                : SanitizeName(document.CustomFileName);

            var fileName =
                $"{customFileName}_{DateTime.Now:yyyyMMdd_HHmm}.json";

            var filePath = Path.Combine(folderPath, fileName);

            // Serialize document
            var json = JsonSerializer.Serialize(
                document,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            await File.WriteAllTextAsync(
                filePath,
                json,
                Encoding.UTF8,
                cancellationToken);

            return filePath;
        }

        // =====================================================
        // GET DOCUMENT BY ID
        // =====================================================

        public async Task<SavedDocumentDto?> GetByIdAsync(
            string id,
            CancellationToken cancellationToken = default)
        {
            if (!Guid.TryParseExact(id, "N", out _))
                return null;

            var rootPath = GetRootPath();

            if (!Directory.Exists(rootPath))
                return null;

            foreach (var file in Directory.GetFiles(
                         rootPath,
                         "*.json",
                         SearchOption.AllDirectories))
            {
                cancellationToken.ThrowIfCancellationRequested();

                var json = await File.ReadAllTextAsync(
                    file,
                    cancellationToken);

                var document =
                    JsonSerializer.Deserialize<SavedDocumentDto>(json);

                if (document?.Id == id)
                    return document;
            }

            return null;
        }

        public async Task<bool> DeleteAsync(
            string id,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(id))
                return false;

            var rootPath = GetRootPath(); // Use your existing root-path logic.

            if (!Directory.Exists(rootPath))
                return false;

            var files = Directory.GetFiles(
                rootPath,
                "*.json",
                SearchOption.AllDirectories);

            foreach (var file in files)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var json = await File.ReadAllTextAsync(
                    file,
                    cancellationToken);

                var document = JsonSerializer.Deserialize<SavedDocumentDto>(json);

                if (document == null || document.Id != id)
                    continue;

                File.Delete(file);

                return true;
            }

            return false;
        }

        public async Task<bool> UpdateAsync(
            SavedDocumentDto document,
            CancellationToken cancellationToken = default)
        {
            if (document == null ||
                string.IsNullOrWhiteSpace(document.Id))
            {
                return false;
            }

            var rootPath = GetRootPath();

            if (!Directory.Exists(rootPath))
                return false;

            var files = Directory.EnumerateFiles(
                rootPath,
                "*.json",
                SearchOption.AllDirectories);

            foreach (var file in files)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var json = await File.ReadAllTextAsync(
                    file,
                    cancellationToken);

                var existingDocument =
                    JsonSerializer.Deserialize<SavedDocumentDto>(json);

                if (existingDocument == null ||
                    existingDocument.Id != document.Id)
                {
                    continue;
                }

                // Preserve original ID and creation date.
                document.Id = existingDocument.Id;
                document.CreatedDate = existingDocument.CreatedDate;

                var updatedJson = JsonSerializer.Serialize(
                    document,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

                await File.WriteAllTextAsync(
                    file,
                    updatedJson,
                    cancellationToken);

                return true;
            }

            return false;
        }

        // =====================================================
        // GET ALL DOCUMENTS
        // =====================================================

        public async Task<IReadOnlyList<SavedDocumentDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            var documents = new List<SavedDocumentDto>();

            var rootPath = GetRootPath();

            if (!Directory.Exists(rootPath))
                return documents;

            var files = Directory.GetFiles(
                rootPath,
                "*.json",
                SearchOption.AllDirectories);

            foreach (var file in files)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var json = await File.ReadAllTextAsync(
                    file,
                    cancellationToken);

                var document =
                    JsonSerializer.Deserialize<SavedDocumentDto>(json);

                if (document != null)
                    documents.Add(document);
            }

            return documents
                .OrderByDescending(x => x.CreatedDate)
                .ToList();
        }

        // =====================================================
        // ROOT PATH
        // =====================================================

        private string GetRootPath()
        {
            if (string.IsNullOrWhiteSpace(options.RootPath))
            {
                throw new InvalidOperationException(
                    "DocumentStorage:RootPath is not configured.");
            }

            var rootPath = options.RootPath;

            if (!Path.IsPathRooted(rootPath))
            {
                rootPath = Path.Combine(
                    environment.ContentRootPath,
                    rootPath);
            }

            return Path.GetFullPath(rootPath);
        }

        // =====================================================
        // SANITIZE FOLDER / FILE NAME
        // =====================================================

        private static string SanitizeName(string value)
        {
            var invalidCharacters = Path.GetInvalidFileNameChars();

            var sanitized = new string(
                value.Trim()
                    .Select(c =>
                        invalidCharacters.Contains(c) ? '_' : c)
                    .ToArray());

            sanitized = sanitized.Trim('.', ' ');

            return string.IsNullOrWhiteSpace(sanitized)
                ? "Untitled"
                : sanitized;
        }
    }
}
