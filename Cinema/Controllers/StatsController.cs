using Cinema.Data;
using Cinema.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cinema.Controllers
{
    [Authorize(Roles = "Admin,Owner")]
    public class StatsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StatsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(DateTime? from, DateTime? to)
        {
            // 1. Встановлюємо дати за замовчуванням (останні 30 днів)
            var startDate = from ?? DateTime.Now.AddDays(-30);
            var endDate = to ?? DateTime.Now;

            // 2. Завантажуємо всі продані квитки за цей період
            // Нам потрібно: Ticket -> Session -> Movie
            var tickets = await _context.Tickets
                .Include(t => t.Session)
                .ThenInclude(s => s.Movie)
                .Include(t => t.Order) // Щоб перевірити дату покупки
                .Where(t => t.Order.OrderTime >= startDate && t.Order.OrderTime <= endDate)
                .ToListAsync();

            var model = new StatsViewModel
            {
                FromDate = startDate,
                ToDate = endDate,
                TotalTicketsSold = tickets.Count,
                // Рахуємо суму (беремо ціну з сеансу кожного квитка)
                TotalRevenue = tickets.Sum(t => t.Session.Price)
            };

            // 3. Готуємо дані для графіка "Топ фільмів"
            var moviesGrouped = tickets
                .GroupBy(t => t.Session.Movie.Title)
                .Select(g => new { Title = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(5) // Топ 5 фільмів
                .ToList();

            model.MovieTitles = moviesGrouped.Select(x => x.Title).ToList();
            model.MovieTicketCounts = moviesGrouped.Select(x => x.Count).ToList();

            // 4. Готуємо дані для графіка "Виручка по днях"
            var dailyGrouped = tickets
                .GroupBy(t => t.Order.OrderTime.Date)
                .Select(g => new { Date = g.Key, Revenue = g.Sum(t => t.Session.Price) })
                .OrderBy(x => x.Date)
                .ToList();

            model.DateLabels = dailyGrouped.Select(x => x.Date.ToString("dd MMM")).ToList();
            model.DailyRevenue = dailyGrouped.Select(x => x.Revenue).ToList();

            return View(model);
        }
    }
}