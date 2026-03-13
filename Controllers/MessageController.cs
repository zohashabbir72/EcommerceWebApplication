using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EcommerceMVC.Models;
using System.Threading.Tasks;

namespace EcommerceMVC.Controllers
{
    public class MessageController : Controller
    {
        private readonly ILogger<MessageController> _logger;

        public MessageController(ILogger<MessageController> logger)
        {
            _logger = logger;
        }

        // GET: /Message/Index - Contact Page
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // GET: /Message/Contact - Alternative route
        [HttpGet]
        public IActionResult Contact()
        {
            return View("Index"); // Same view as Index
        }

        // POST: /Message/Send - Handle form submission
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(Message model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Here you can:
                    // 1. Save to database
                    // 2. Send email
                    // 3. Notify admin

                    _logger.LogInformation($"Contact message from {model.Email}: {model.Subject}");

                    TempData["SuccessMessage"] = "Your message has been sent successfully! We'll get back to you soon.";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error sending contact message");
                    ModelState.AddModelError("", "An error occurred while sending your message. Please try again.");
                }
            }

            return View("Index", model);
        }
    }
}