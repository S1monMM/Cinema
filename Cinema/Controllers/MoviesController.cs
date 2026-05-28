using Cinema.Data;
using Cinema.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cinema.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _appEnvironment; // Для роботи з файлами

        public MoviesController(ApplicationDbContext context, IWebHostEnvironment appEnvironment)
        {
            _context = context;
            _appEnvironment = appEnvironment;
        }

        // GET: Movies
        public async Task<IActionResult> Index(int page = 1)
        {
            int pageSize = 10; // Кількість фільмів у таблиці на одній сторінці

            var moviesQuery = _context.Movies.AsQueryable();

            // 1. Рахуємо загальну кількість
            int totalItems = await moviesQuery.CountAsync();

            // 2. Отримуємо дані для конкретної сторінки (сортуємо, щоб нові були зверху)
            var movies = await moviesQuery
                .OrderByDescending(m => m.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // 3. Передаємо дані про пагінацію
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            return View(movies);
        }

        // GET: Movies/Details/5 (Публічний для всіх)
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _context.Movies
                .Include(m => m.Sessions)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null) return NotFound();

            return View(movie);
        }

        // GET: Create
        [Authorize(Roles = "Admin,Owner")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Owner")]
        public async Task<IActionResult> Create(Movie movie, IFormFile? uploadImage)
        {
            if (ModelState.IsValid)
            {
                // 1. Спочатку зберігаємо фільм, щоб отримати ID
                _context.Add(movie);
                await _context.SaveChangesAsync();

                // 2. Якщо завантажили картинку - зберігаємо її з іменем {id}.jpg
                if (uploadImage != null)
                {
                    // Шлях: wwwroot/images/5.jpg
                    string path = "/images/" + movie.Id + ".jpg";

                    using (var fileStream = new FileStream(_appEnvironment.WebRootPath + path, FileMode.Create))
                    {
                        await uploadImage.CopyToAsync(fileStream);
                    }
                }

                return RedirectToAction(nameof(Index));
            }
            return View(movie);
        }

        // GET: Edit
        [Authorize(Roles = "Admin,Owner")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Owner")]
        public async Task<IActionResult> Edit(int id, Movie movie, IFormFile? uploadImage)
        {
            if (id != movie.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(movie);
                    await _context.SaveChangesAsync();

                    // Оновлення картинки (якщо завантажили нову)
                    if (uploadImage != null)
                    {
                        string path = "/images/" + movie.Id + ".jpg";
                        using (var fileStream = new FileStream(_appEnvironment.WebRootPath + path, FileMode.Create))
                        {
                            await uploadImage.CopyToAsync(fileStream);
                        }
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Movies.Any(e => e.Id == movie.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(movie);
        }

        // GET: Delete
        [Authorize(Roles = "Admin,Owner")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _context.Movies
                .Include(m => m.Sessions) // Перевіряємо зв'язки
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null) return NotFound();

            return View(movie);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Owner")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.Include(m => m.Sessions).FirstOrDefaultAsync(m => m.Id == id);

            // ЗАХИСТ: Не можна видалити фільм, якщо є сеанси
            if (movie.Sessions.Any())
            {
                // Додаємо помилку і повертаємо на сторінку видалення
                ModelState.AddModelError("", "Неможливо видалити фільм, оскільки для нього існують створені сеанси. Спочатку видаліть сеанси.");
                return View(movie);
            }

            // Видаляємо картинку (опціонально)
            var imagePath = _appEnvironment.WebRootPath + "/images/" + movie.Id + ".jpg";
            if (System.IO.File.Exists(imagePath))
            {
                System.IO.File.Delete(imagePath);
            }

            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}