
using Microsoft.AspNetCore.Mvc;
using NotifyWebApp.Models;
using NotifyWebApp.Services;

namespace NotifyWebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IEmailSender _emailSender;
        private readonly ILogger<HomeController> _logger;

        public HomeController(
            IEmailSender emailSender,
            ILogger<HomeController> logger)
        {
            _emailSender = emailSender;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new NotificationViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(
            NotificationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await _emailSender.SendAsync(
                    model.Recipient,
                    model.Subject,
                    model.Message,
                    model.Attachment);

                TempData["StatusMessage"] =
                    "Уведомление успешно отправлено!";

                TempData["StatusType"] = "success";
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка при отправке письма получателю {Recipient}",
                    model.Recipient);

                TempData["StatusMessage"] =
                    "Не удалось отправить уведомление. Проверьте настройки почты.";

                TempData["StatusType"] = "danger";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
