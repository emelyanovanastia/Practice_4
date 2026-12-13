using ChatApp.Data;
using ChatApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Globalization;

namespace ChatApp.Controllers
{
    public class HomeController : Controller
    {

        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return View(new List<MessageModel>());
            }

            var messages = await _db.Messages
                .AsNoTracking()
                .ToListAsync();

            messages = messages
                .OrderBy(m => DateTime.ParseExact(m.Date, "dd.MM.yyyy HH:mm:ss", CultureInfo.InvariantCulture))
                .ToList();

            return View(messages);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
