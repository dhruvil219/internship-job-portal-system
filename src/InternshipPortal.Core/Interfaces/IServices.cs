using InternshipPortal.Core.DTOs;
using InternshipPortal.Core.Entities;

namespace InternshipPortal.Core.Interfaces
{
    /// <summary>
    /// Service interfaces for business logic layer.
    /// </summary>
    public interface IAuthService
    {
        Task<AuthResponseDto> LoginAsync(LoginDto dto);
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
        Task<bool> ForgotPasswordAsync(ForgotPasswordDto dto);
        Task<bool> ResetPasswordAsync(ResetPasswordDto dto);
        Task<string> GenerateJwtTokenAsync(ApplicationUser user);
    }

    public interface IFileService
    {
        Task<string> UploadResumeAsync(Stream fileStream, string fileName, string contentType);
        Task<string> UploadImageAsync(Stream fileStream, string fileName, string contentType);
        Task<bool> DeleteFileAsync(string filePath);
        string GetFileUrl(string filePath);
    }

    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body);
        Task SendApplicationConfirmationAsync(string to, string jobTitle, string companyName);
        Task SendStatusUpdateAsync(string to, string jobTitle, string status);
        Task SendWelcomeEmailAsync(string to, string fullName);
    }

    public interface IDashboardService
    {
        Task<AdminDashboardDto> GetAdminDashboardAsync();
        Task<RecruiterDashboardDto> GetRecruiterDashboardAsync(string userId);
        Task<StudentDashboardDto> GetStudentDashboardAsync(string userId);
    }

    /// <summary>
    /// Service to handle processing and response generation for the AI Career Advisor Chatbot.
    /// </summary>
    public interface IChatbotService
    {
        Task<ChatResponseDto> GetResponseAsync(string message, string? userId = null);
    }
}
