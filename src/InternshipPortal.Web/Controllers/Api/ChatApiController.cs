using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using InternshipPortal.Core.DTOs;
using InternshipPortal.Core.Interfaces;

namespace InternshipPortal.Web.Controllers.Api
{
    /// <summary>
    /// API Controller handling client requests for the AI Chatbot Advisor.
    /// Exposes a POST endpoint at /api/chat.
    /// </summary>
    [ApiController]
    [Route("api/chat")]
    public class ChatApiController : ControllerBase
    {
        private readonly IChatbotService _chatbotService;

        public ChatApiController(IChatbotService chatbotService)
        {
            _chatbotService = chatbotService;
        }

        /// <summary>
        /// Receives user message, identifies authenticated session user, and returns Chatbot response.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> SendMessage([FromBody] ChatRequestDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest(new ChatResponseDto 
                { 
                    Response = "Message cannot be empty.", 
                    Success = false 
                });
            }

            try
            {
                // Retrieve User ID if authenticated via cookie
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var response = await _chatbotService.GetResponseAsync(request.Message, userId);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ChatResponseDto
                {
                    Response = $"An error occurred while processing your request: {ex.Message}",
                    Success = false
                });
            }
        }
    }
}
