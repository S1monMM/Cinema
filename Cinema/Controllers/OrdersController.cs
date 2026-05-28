using Cinema.Data;
using Cinema.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cinema.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrdersController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // СТОРІНКА 1: Історія замовлень (з пагінацією та деталями квитків)
        public async Task<IActionResult> Index(int page = 1)
        {
            var user = await _userManager.GetUserAsync(User);
            int pageSize = 5; // Показуємо 5 замовлень на сторінці

            // 1. Формуємо запит
            var ordersQuery = _context.Orders
                .Include(o => o.Tickets)
                    .ThenInclude(t => t.Session)
                        .ThenInclude(s => s.Movie)
                .Where(o => o.UserId == user.Id)
                .OrderByDescending(o => o.OrderTime); // Спочатку нові

            // 2. Рахуємо загальну кількість
            int totalOrders = await ordersQuery.CountAsync();

            // 3. Беремо потрібну сторінку
            var orders = await ordersQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // 4. Передаємо пагінацію у View
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalOrders / pageSize);

            return View(orders);
        }

        // СТОРІНКА 2: Мої Квитки (з пагінацією)
        public async Task<IActionResult> Tickets(int page = 1)
        {
            var user = await _userManager.GetUserAsync(User);
            int pageSize = 5; // Кількість квитків на одній сторінці

            // 1. Формуємо запит (але ще НЕ виконуємо його в БД)
            var ticketsQuery = _context.Tickets
                .Include(t => t.Order)
                .Include(t => t.Session)
                    .ThenInclude(s => s.Movie)
                .Where(t => t.Order.UserId == user.Id)
                .OrderByDescending(t => t.Session.StartTime); // Спочатку свіжі

            // 2. Рахуємо загальну кількість (для кнопок 1, 2, 3...)
            int totalTickets = await ticketsQuery.CountAsync();

            // 3. Завантажуємо тільки потрібну сторінку
            var tickets = await ticketsQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // 4. Передаємо дані про сторінки у View
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalTickets / pageSize);

            return View(tickets);
        }
    }
}