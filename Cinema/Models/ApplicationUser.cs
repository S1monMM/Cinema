using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cinema.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required(ErrorMessage = "Вкажіть ім'я")]
        [Display(Name = "Ім'я")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Ім'я має бути від 2 до 50 символів")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Вкажіть прізвище")]
        [Display(Name = "Прізвище")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Прізвище має бути від 2 до 50 символів")]
        public string Surname { get; set; } = "";

        // PhoneNumber видалили, бо він вже є в IdentityUser

        [Required(ErrorMessage = "Вкажіть рік народження")]
        [Display(Name = "Рік народження")]
        [Range(1900, 2100, ErrorMessage = "Введіть коректний рік")]
        public int YearOfBirth { get; set; }

        [Display(Name = "Дата реєстрації")]
        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        // Зв'язок із замовленнями
        public List<Order> Orders { get; set; } = new List<Order>();

        // --- ЗРУЧНИЙ БОНУС ---
        // Це поле не створюється в базі даних ([NotMapped]), 
        // але ви можете використовувати user.FullName у коді, щоб отримати повне ім'я
        [NotMapped]
        public string FullName => $"{Name} {Surname}";
    }
}
