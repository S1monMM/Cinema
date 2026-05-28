using System.ComponentModel.DataAnnotations;

namespace Cinema.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Вкажіть назву фільму")]
        [Display(Name = "Назва")]
        public string Title { get; set; }

        [Display(Name = "Опис")]
        public string Description { get; set; } = "";

        [Display(Name = "Режисер")]
        public string Director { get; set; } = "";

        // --- НОВІ ПОЛЯ ---

        [Display(Name = "Сценарій")]
        public string Screenplay { get; set; } = "";

        [Display(Name = "У головних ролях")]
        public string Cast { get; set; } = ""; // Наприклад: "Леонардо Ді Капріо, Бред Пітт"

        [Display(Name = "Країна")]
        public string Country { get; set; } = "";

        [Display(Name = "Вік")]
        public int AgeRestriction { get; set; } // Наприклад: 16 (буде відображатися як 16+)

        [Display(Name = "YouTube Трейлер (посилання)")]
        public string? TrailerUrl { get; set; } // Сюди адмін вставить посилання

        // ------------------

        [Display(Name = "Жанр")]
        public string Genre { get; set; } = "";

        [Range(1, 300)]
        [Display(Name = "Тривалість (хв)")]
        public int Duration { get; set; }

        public List<Session> Sessions { get; set; } = new List<Session>();
    }
}
