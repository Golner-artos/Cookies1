using WebApplication21.Models;
using Microsoft.AspNetCore.Mvc;


namespace WebApplication21.Controllers
{
    public class HomeController : Controller
    {
        private static readonly List<News> _news = new()
        {
            new News { Id = 1, Date = new DateTime(2026, 12, 1),
                Title = "Запуск блога",
                Text = "Добро пожаловать в мой личный блог! Здесь я буду публиковать заметки." },
            new News { Id = 2, Date = new DateTime(2026, 12, 5),
                Title = "Изучаю ASP.NET Core",
                Text = "Разбираюсь с контроллерами, представлениями и работой с cookie." },
            new News { Id = 3, Date = new DateTime(2026, 12, 10),
                Title = "Тёмная тема",
                Text = "Теперь блог можно читать в тёмной теме — загляните в «Настройки чтения»." }
        };

        public IActionResult Index()
        {
            var sorted = _news.OrderByDescending(n => n.Date).ToList();
            return View(sorted);
        }

        [HttpGet]
        public IActionResult Settings()
        {
            ViewBag.Theme = ReadingSettings.Normalize(
                Request.Cookies[ReadingSettings.CookieName]);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Settings(string theme)
        {
            theme = ReadingSettings.Normalize(theme);

            var options = new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddDays(30), // храним 30 дней
                HttpOnly = true,
                IsEssential = true
            };
            Response.Cookies.Append(ReadingSettings.CookieName, theme, options);

            TempData["Message"] = "Настройки сохранены";

            return RedirectToAction(nameof(Settings));
        }
    }
}
