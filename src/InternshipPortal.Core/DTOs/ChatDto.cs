namespace InternshipPortal.Core.DTOs
{
    /// <summary>
    /// Data transfer object representing the user's chat message request.
    /// </summary>
    public class ChatRequestDto
    {
        public string? Message { get; set; }
    }

    /// <summary>
    /// Data transfer object representing the AI Chatbot's response.
    /// </summary>
    public class ChatResponseDto
    {
        public string? Response { get; set; }
        public bool Success { get; set; } = true;
    }
}
