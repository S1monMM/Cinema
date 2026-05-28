using Cinema.Data;
using Cinema.Models;
using Cinema.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cinema.Controllers
{
    [Authorize(Roles = "Owner")]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;

        public UsersController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            int pageSize = 10;

            // 1. Формуємо запит через Set<ApplicationUser>, щоб отримати правильний тип даних
            var query = from user in _context.Set<ApplicationUser>()

                            // З'єднуємо з таблицею зв'язків (UserRoles)
                            // Використовуємо Set<IdentityUserRole<string>>, бо в стандартному IdentityDbContext немає прямого доступу до UserRoles
                        join userRole in _context.Set<IdentityUserRole<string>>()
                        on user.Id equals userRole.UserId into ur
                        from userRole in ur.DefaultIfEmpty() // Left Join (щоб бачити і тих, хто без ролі)

                            // З'єднуємо з таблицею Ролей
                        join role in _context.Roles on userRole.RoleId equals role.Id into r
                        from role in r.DefaultIfEmpty()

                        select new
                        {
                            User = user,
                            RoleName = role.Name
                        };

            // 2. Сортування за пріоритетом ролей (Owner -> Admin -> User)
            var sortedQuery = query.OrderByDescending(x =>
                x.RoleName == "Owner" ? 3 :  // Найвищий пріоритет
                x.RoleName == "Admin" ? 2 :  // Середній
                1                            // Звичайні користувачі (або null)
            ).ThenBy(x => x.User.Email);     // Додатково сортуємо за Email

            // 3. Рахуємо кількість для пагінації
            int totalUsers = await sortedQuery.CountAsync();

            // 4. Отримуємо дані (повертаємо тільки об'єкт User для View)
            var users = await sortedQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => x.User) // Перетворюємо назад у список ApplicationUser
                .ToListAsync();

            // 5. Передаємо пагінацію
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalUsers / pageSize);

            return View(users);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string userId)
        {
            ApplicationUser user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            var userRoles = await _userManager.GetRolesAsync(user);

            // Отримуємо всі ролі, АЛЕ фільтруємо їх
            // 1. Прибираємо "Owner" (щоб не можна було створити другого власника)
            // 2. Прибираємо "Client" (якщо він вам заважає і ви використовуєте просто "user")
            var allowedRoles = _roleManager.Roles
                .Where(r => r.Name != "Owner" && r.Name != "Client")
                .ToList();

            ChangeRoleViewModel model = new ChangeRoleViewModel
            {
                UserId = user.Id,
                UserEmail = user.Email,
                AllRoles = allowedRoles, // Передаємо вже відфільтрований список
                UserRole = userRoles.FirstOrDefault() ?? "user"
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(string userId, string newRole)
        {
            ApplicationUser user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            // 1. Спочатку видаляємо ВСІ старі ролі користувача
            var userRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, userRoles);

            // 2. Якщо обрана роль не "user" (звичайний), то додаємо нову роль
            if (newRole != "user")
            {
                // Перевіряємо, чи існує така роль у базі, щоб не було помилок
                var roleExists = await _roleManager.RoleExistsAsync(newRole);
                if (roleExists)
                {
                    await _userManager.AddToRoleAsync(user, newRole);
                }
            }

            return RedirectToAction("Index");
        }
    }
}