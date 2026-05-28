using Cinema.Data;
using Cinema.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cinema.Controllers
{
    [Authorize]
    public class TicketsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public TicketsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Buy(int sessionId)
        {
            var user = await _userManager.GetUserAsync(User);

            var session = await _context.Sessions
                .Include(s => s.Movie)
                .Include(s => s.Tickets)
                .ThenInclude(t => t.Order) // Важливо: підвантажуємо Order, щоб бачити чий квиток
                .FirstOrDefaultAsync(s => s.Id == sessionId);

            if (session == null) return NotFound();

            // Рахуємо, скільки квитків ВЖЕ купив цей користувач на цей сеанс
            int userTicketsCount = session.Tickets.Count(t => t.Order != null && t.Order.UserId == user.Id);

            // Передаємо це значення у View
            ViewBag.UserTicketsCount = userTicketsCount;

            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Buy(int sessionId, List<int> selectedSeats)
        {
            var user = await _userManager.GetUserAsync(User);

            // Валідація
            if (selectedSeats == null || !selectedSeats.Any())
            {
                return RedirectToAction("Buy", new { sessionId });
            }

            var session = await _context.Sessions
                .Include(s => s.Tickets)
                .FirstOrDefaultAsync(s => s.Id == sessionId);

            if (session == null) return NotFound();

            // Перевірка ліміту (10 квитків)
            // Рахуємо старі + нові
            int existingUserTickets = await _context.Tickets
                .Include(t => t.Order)
                .CountAsync(t => t.SessionId == sessionId && t.Order.UserId == user.Id);

            if ((existingUserTickets + selectedSeats.Count) > 10)
            {
                // Тут можна додати TempData["Error"] = "Limit exceeded";
                return RedirectToAction("Buy", new { sessionId });
            }

            // Створення замовлення
            var order = new Order
            {
                UserId = user.Id,
                OrderTime = DateTime.Now,
                TotalPrice = selectedSeats.Count * session.Price
            };

            // Додавання квитків
            foreach (var seatNum in selectedSeats)
            {
                // Фінальна перевірка, чи не зайняли місце прямо перед нами
                bool isTaken = session.Tickets.Any(t => t.SeatNumber == seatNum);
                if (!isTaken)
                {
                    var ticket = new Ticket
                    {
                        SessionId = sessionId,
                        SeatNumber = seatNum,
                        Order = order
                    };
                    _context.Tickets.Add(ticket);
                }
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Orders"); // Або на сторінку успіху
        }
    }
}