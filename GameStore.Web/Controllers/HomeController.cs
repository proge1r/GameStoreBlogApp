using Microsoft.AspNetCore.Mvc;
using GameStore.Web.Models;

namespace GameStore.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        var news = new List<News>
        {
            new News { Id = 1, Title = "Cyberpunk Update", Content = "New patch 2.1 is out now!", PublishedAt = DateTime.Now.AddDays(-1) },
            new News { Id = 2, Title = "Steam Deck 2 Rumors", Content = "Is the new handheld coming in 2026?", PublishedAt = DateTime.Now.AddHours(-5) },
            new News { Id = 3, Title = "Top 10 Indie Games", Content = "Check out our latest picks for this month.", PublishedAt = DateTime.Now }
        };

        return View(news);
    }
}