using InternshipPortal.Core.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace InternshipPortal.Infrastructure.Services
{
    /// <summary>
    /// File service for handling resume and image uploads.
    /// Stores files in wwwroot/uploads directory.
    /// </summary>
    public class FileService : IFileService
    {
        private readonly string _uploadPath;
        private readonly ILogger<FileService> _logger;

        public FileService(IConfiguration configuration, ILogger<FileService> logger)
        {
            _logger = logger;
            _uploadPath = configuration["FileStorage:UploadPath"] ?? "wwwroot/uploads";
        }

        public async Task<string> UploadResumeAsync(Stream fileStream, string fileName, string contentType)
        {
            var allowedTypes = new[] { "application/pdf", "application/msword",
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document" };

            if (!allowedTypes.Contains(contentType))
                throw new InvalidOperationException("Only PDF and Word documents are allowed.");

            var resumePath = Path.Combine(_uploadPath, "resumes");
            Directory.CreateDirectory(resumePath);

            var uniqueName = $"{Guid.NewGuid()}_{Path.GetFileName(fileName)}";
            var filePath = Path.Combine(resumePath, uniqueName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await fileStream.CopyToAsync(stream);

            _logger.LogInformation("Resume uploaded: {FileName} -> {FilePath}", fileName, filePath);
            return $"/uploads/resumes/{uniqueName}";
        }

        public async Task<string> UploadImageAsync(Stream fileStream, string fileName, string contentType)
        {
            var allowedTypes = new[] { "image/jpeg", "image/png", "image/gif", "image/webp" };

            if (!allowedTypes.Contains(contentType))
                throw new InvalidOperationException("Only JPEG, PNG, GIF, and WebP images are allowed.");

            var imagePath = Path.Combine(_uploadPath, "images");
            Directory.CreateDirectory(imagePath);

            var uniqueName = $"{Guid.NewGuid()}_{Path.GetFileName(fileName)}";
            var filePath = Path.Combine(imagePath, uniqueName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await fileStream.CopyToAsync(stream);

            _logger.LogInformation("Image uploaded: {FileName} -> {FilePath}", fileName, filePath);
            return $"/uploads/images/{uniqueName}";
        }

        public Task<bool> DeleteFileAsync(string filePath)
        {
            try
            {
                var fullPath = Path.Combine("wwwroot", filePath.TrimStart('/'));
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                    _logger.LogInformation("File deleted: {FilePath}", fullPath);
                    return Task.FromResult(true);
                }
                return Task.FromResult(false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting file: {FilePath}", filePath);
                return Task.FromResult(false);
            }
        }

        public string GetFileUrl(string filePath) => filePath;
    }

    /// <summary>
    /// Email service placeholder. In production, integrate with 
    /// SendGrid, Mailgun, or SMTP.
    /// </summary>
    public class EmailService : IEmailService
    {
        private readonly ILogger<EmailService> _logger;

        public EmailService(ILogger<EmailService> logger)
        {
            _logger = logger;
        }

        public Task SendEmailAsync(string to, string subject, string body)
        {
            // TODO: Integrate with SendGrid/SMTP in production
            _logger.LogInformation("Email sent to {To}: {Subject}", to, subject);
            return Task.CompletedTask;
        }

        public Task SendApplicationConfirmationAsync(string to, string jobTitle, string companyName)
        {
            _logger.LogInformation("Application confirmation email sent to {To} for {JobTitle} at {Company}",
                to, jobTitle, companyName);
            return Task.CompletedTask;
        }

        public Task SendStatusUpdateAsync(string to, string jobTitle, string status)
        {
            _logger.LogInformation("Status update email sent to {To}: {JobTitle} - {Status}",
                to, jobTitle, status);
            return Task.CompletedTask;
        }

        public Task SendWelcomeEmailAsync(string to, string fullName)
        {
            _logger.LogInformation("Welcome email sent to {To} ({FullName})", to, fullName);
            return Task.CompletedTask;
        }
    }
}
