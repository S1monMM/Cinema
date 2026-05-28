using Cinema.Data;
using Cinema.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Cinema.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

      
public async Task<IActionResult> Index(string searchString, string movieGenre, int? ageRestriction, DateTime? filterDate, TimeSpan? filterTimeFrom, int page = 1)
        {
            var movies = _context.Movies.Include(m => m.Sessions).AsQueryable();

            // 1. Фільтрація по фільму
            if (!string.IsNullOrEmpty(searchString))
            {
                movies = movies.Where(s => s.Title.Contains(searchString));
            }
            if (!string.IsNullOrEmpty(movieGenre))
            {
                movies = movies.Where(x => x.Genre == movieGenre);
            }
            if (ageRestriction.HasValue)
            {
                movies = movies.Where(x => x.AgeRestriction <= ageRestriction);
            }

            // 2. ВИПРАВЛЕНА ФІЛЬТРАЦІЯ ПО СЕАНСАХ
            // Усі умови (і дата, і час) мають виконуватись для ОДНОГО сеансу
            if (filterDate.HasValue || filterTimeFrom.HasValue)
            {
                movies = movies.Where(m => m.Sessions.Any(s =>
                    (!filterDate.HasValue || s.StartTime.Date == filterDate.Value.Date) &&
                    (!filterTimeFrom.HasValue || s.StartTime.TimeOfDay >= filterTimeFrom.Value) &&
                    s.StartTime >= DateTime.Now // Приховуємо минулі сеанси
                ));
            }

            // 3. Сортування та пагінація
            movies = movies.OrderByDescending(m => m.Id);

            int pageSize = 8;
            int totalItems = await movies.CountAsync();

            var pagedMovies = await movies
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Передача даних у View
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            IQueryable<string> genreQuery = _context.Movies.OrderBy(m => m.Genre).Select(m => m.Genre).Distinct();
            ViewBag.MovieGenre = new SelectList(await genreQuery.ToListAsync(), movieGenre);

            // Збереження фільтрів для View
            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentGenre"] = movieGenre;
            ViewData["CurrentAge"] = ageRestriction;
            ViewData["CurrentDate"] = filterDate?.ToString("yyyy-MM-dd");

            // Форматуємо час для правильного відображення в <input type="time">
            ViewData["CurrentTime"] = filterTimeFrom?.ToString(@"hh\:mm");

            return View(pagedMovies);
        }

        // ... (Privacy, Error методи без змін)
        public IActionResult Privacy()
        {
            return View();
        }
    }
}