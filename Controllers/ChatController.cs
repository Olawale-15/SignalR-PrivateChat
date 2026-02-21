using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OneToOneChat.UserService;
using System.Security.Claims;

namespace OneToOneChat.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ChatController : ControllerBase
    {
        private readonly IUserConnectionManager _connectionManager;

        public ChatController(IUserConnectionManager connectionManager)
        {
            _connectionManager = connectionManager;
        }

        // Get current logged in user ID
        private string GetCurrentUserId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }

        // Get online users
        [HttpGet("online-users")]
        public IActionResult GetOnlineUsers()
        {
            var users = _connectionManager.GetOnlineUsers();

            return Ok(new
            {
                success = true,
                users = users
            });
        }

        // Get current user info
        [HttpGet("me")]
        public IActionResult GetCurrentUser()
        {
            return Ok(new
            {
                userId = GetCurrentUserId(),
                username = User.Identity.Name
            });
        }

        // Example endpoint for Angular initial load
        [HttpGet("status")]
        public IActionResult GetStatus()
        {
            return Ok("Chat API is running");
        }
    }
}
