using Microsoft.AspNetCore.Mvc;
using MiniCms.Models;

namespace MiniCms.Controllers
{
    public class ContactController : Controller
    {
        private readonly ILogger<ContactController> _logger;

        public ContactController(ILogger<ContactController> logger)
        {
            _logger = logger;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Send([FromForm] ContactMessage contactMessage)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { message = "Please fill in all fields correctly." });
            }

            // In a real-world project: send an email or save it to the database here.
            _logger.LogInformation("Contact message received.");

            return Ok(new { message = "Thank you, we have received your message." });
        }
    }
}
