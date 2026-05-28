using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Sockets;

namespace Cinema.Models
{
    public class Session
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Дата та час початку")]
        public DateTime StartTime { get; set; }

        [Required]
        [Range(0, 5000)]
        [DataType(DataType.Currency)]
        [Display(Name = "Ціна квитка (грн)")]
        public decimal Price { get; set; }

        // Фіксуємо кількість місць (за замовчуванням 50)
        [Display(Name = "Всього місць")]
        public int Capacity { get; set; } = 50;

        public int MovieId { get; set; }
        [ForeignKey("MovieId")]
        public Movie? Movie { get; set; }

        public List<Ticket>? Tickets { get; set; } = new List<Ticket>();
    }
}
