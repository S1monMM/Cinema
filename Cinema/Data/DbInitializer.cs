using Cinema.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Cinema.Data
{
    public class DbInitializer
    {
        public static async Task Initialize(IServiceProvider serviceProvider, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // ==========================================
            // 1. РОЛІ
            // ==========================================
            string[] roleNames = { "Owner", "Admin", "Client" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // ==========================================
            // 2. ВЛАСНИК
            // ==========================================
            var ownerEmail = "owner@cinema.com";
            if (await userManager.FindByEmailAsync(ownerEmail) == null)
            {
                var newOwner = new ApplicationUser
                {
                    UserName = ownerEmail,
                    Email = ownerEmail,
                    Name = "Cinema",
                    Surname = "Owner",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(newOwner, "OwnerPassword123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(newOwner, "Owner");
                }
            }

            // ==========================================
            // 3. ФІЛЬМИ
            // ==========================================
            if (await context.Movies.AnyAsync())
            {
                return; // Якщо база не пуста - виходимо
            }

            var movies = new List<Movie>
            {
                new Movie { Title = "Dune: Part Two", Description = "Paul Atreides unites with Chani and the Fremen.", Director = "Denis Villeneuve", Screenplay = "Denis Villeneuve", Cast = "Timothée Chalamet, Zendaya", Country = "USA", AgeRestriction = 12, TrailerUrl = "https://www.youtube.com/embed/Way9Dexny3w", Genre = "Sci-Fi", Duration = 166 },
                new Movie { Title = "Oppenheimer", Description = "The story of American scientist J. Robert Oppenheimer.", Director = "Christopher Nolan", Screenplay = "Christopher Nolan", Cast = "Cillian Murphy, Emily Blunt", Country = "USA", AgeRestriction = 16, TrailerUrl = "https://www.youtube.com/embed/uYPbbksJxIg", Genre = "Drama", Duration = 180 },
                new Movie { Title = "Spider-Man: Across the Spider-Verse", Description = "Miles Morales catapults across the Multiverse.", Director = "Joaquim Dos Santos", Screenplay = "Phil Lord", Cast = "Shameik Moore, Hailee Steinfeld", Country = "USA", AgeRestriction = 0, TrailerUrl = "https://www.youtube.com/embed/cqGjhVJWtEg", Genre = "Animation", Duration = 140 },
                new Movie { Title = "The Batman", Description = "Batman investigates the city's hidden corruption.", Director = "Matt Reeves", Screenplay = "Matt Reeves", Cast = "Robert Pattinson, Zoë Kravitz", Country = "USA", AgeRestriction = 16, TrailerUrl = "https://www.youtube.com/embed/mqqft2x_Aa4", Genre = "Action", Duration = 176 },
                new Movie { Title = "Barbie", Description = "Barbie suffers a crisis that leads her to question her world.", Director = "Greta Gerwig", Screenplay = "Greta Gerwig", Cast = "Margot Robbie, Ryan Gosling", Country = "USA", AgeRestriction = 12, TrailerUrl = "https://www.youtube.com/embed/pBk4NYhWNMM", Genre = "Comedy", Duration = 114 },
                new Movie { Title = "Interstellar", Description = "Explorers travel through a wormhole in space.", Director = "Christopher Nolan", Screenplay = "Jonathan Nolan", Cast = "Matthew McConaughey, Anne Hathaway", Country = "USA", AgeRestriction = 12, TrailerUrl = "https://www.youtube.com/embed/zSWdZVtXT7E", Genre = "Sci-Fi", Duration = 169 },
                new Movie { Title = "Joker", Description = "Arthur Fleck starts a revolution.", Director = "Todd Phillips", Screenplay = "Todd Phillips", Cast = "Joaquin Phoenix, Robert De Niro", Country = "USA", AgeRestriction = 18, TrailerUrl = "https://www.youtube.com/embed/zAGVQLHvwOY", Genre = "Crime", Duration = 122 },
                new Movie { Title = "Inception", Description = "A thief who steals corporate secrets through dream-sharing technology.", Director = "Christopher Nolan", Screenplay = "Christopher Nolan", Cast = "Leonardo DiCaprio, Elliot Page", Country = "USA", AgeRestriction = 12, TrailerUrl = "https://www.youtube.com/embed/YoHD9XEInc0", Genre = "Action", Duration = 148 },
                new Movie { Title = "Parasite", Description = "Greed and class discrimination threaten the relationship between two families.", Director = "Bong Joon Ho", Screenplay = "Bong Joon Ho", Cast = "Song Kang-ho, Lee Sun-kyun", Country = "South Korea", AgeRestriction = 16, TrailerUrl = "https://www.youtube.com/embed/5xH0HfJHsaY", Genre = "Thriller", Duration = 132 },
                new Movie { Title = "Avengers: Endgame", Description = "The Avengers assemble once more in order to reverse Thanos' actions.", Director = "Russo Brothers", Screenplay = "Christopher Markus", Cast = "Robert Downey Jr., Chris Evans", Country = "USA", AgeRestriction = 12, TrailerUrl = "https://www.youtube.com/embed/TcMBFSGVi1c", Genre = "Action", Duration = 181 },
                new Movie { Title = "The Grand Budapest Hotel", Description = "A writer encounters the owner of an aging high-class hotel.", Director = "Wes Anderson", Screenplay = "Wes Anderson", Cast = "Ralph Fiennes, F. Murray Abraham", Country = "USA", AgeRestriction = 16, TrailerUrl = "https://www.youtube.com/embed/1Fg5iWmQjwk", Genre = "Comedy", Duration = 99 },
                new Movie { Title = "Inside Out 2", Description = "Joy, Sadness, Anger, Fear and Disgust meet Anxiety.", Director = "Kelsey Mann", Screenplay = "Meg LeFauve", Cast = "Amy Poehler, Maya Hawke", Country = "USA", AgeRestriction = 0, TrailerUrl = "https://www.youtube.com/embed/LEjhY15eCx0", Genre = "Animation", Duration = 96 }
            };

            // ==========================================
            // 4. ГЕНЕРАЦІЯ "РОЗУМНИХ" СЕАНСІВ
            // ==========================================
            var random = new Random();

            // Початкова дата: 13 лютого 2026
            var startDate = new DateTime(2026, 05, 08);
            int daysToGenerate = 28; // На тиждень вперед
            int cleaningGapMinutes = 20; // Перерва між сеансами

            for (int day = 0; day < daysToGenerate; day++)
            {
                var currentDay = startDate.AddDays(day);

                // Початок роботи кінотеатру: 10:00 ранку
                var currentTimePointer = currentDay.AddHours(10);

                // Останній сеанс має початися не пізніше 23:00
                var closingTime = currentDay.AddHours(23);

                while (currentTimePointer < closingTime)
                {
                    // 1. Обираємо випадковий фільм
                    var movie = movies[random.Next(movies.Count)];

                    // 2. Визначаємо ціну залежно від часу (ранок/день/вечір)
                    decimal price;
                    if (currentTimePointer.Hour < 12) price = 150;       // Ранок
                    else if (currentTimePointer.Hour < 17) price = 200;  // День
                    else price = 250;                                    // Вечір

                    // 3. Додаємо сеанс
                    movie.Sessions.Add(new Session
                    {
                        StartTime = currentTimePointer,
                        Price = price,
                        Capacity = 50
                    });

                    // 4. Розраховуємо час закінчення фільму
                    var endTime = currentTimePointer.AddMinutes(movie.Duration);

                    // 5. Додаємо час на прибирання
                    var timeWithGap = endTime.AddMinutes(cleaningGapMinutes);

                    // 6. ОКРУГЛЕННЯ ЧАСУ
                    // Щоб сеанси не починалися в 12:47, округлюємо до найближчих 10 хвилин ВГОРУ
                    // Наприклад: 12:42 -> 12:50, 14:11 -> 14:20
                    int totalMinutes = timeWithGap.Hour * 60 + timeWithGap.Minute;
                    int remainder = totalMinutes % 10;
                    int minutesToAdd = (remainder == 0) ? 0 : (10 - remainder);

                    // Оновлюємо "вказівник часу" на початок наступного фільму
                    // Важливо: переконатися, що ми не перестрибнули на наступний день тут, 
                    // якщо фільм закінчується після опівночі (це нормально для останнього сеансу)
                    var nextStartTime = timeWithGap.AddMinutes(minutesToAdd);

                    // Якщо наступний сеанс починається вже на наступний день (після півночі), 
                    // або дуже пізно - перериваємо цикл на сьогодні
                    if (nextStartTime.Date > currentDay.Date || nextStartTime.Hour >= 23 && nextStartTime.Minute > 30)
                    {
                        break;
                    }

                    currentTimePointer = nextStartTime;
                }
            }

            await context.Movies.AddRangeAsync(movies);
            await context.SaveChangesAsync();
        }
    }
}