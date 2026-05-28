using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cinema.Models
{
    public class Order
    {
        public int Id { get; set; }

        public DateTime OrderTime { get; set; } = DateTime.Now;

        [DataType(DataType.Currency)]
        public decimal TotalPrice { get; set; }

        public string UserId { get; set; }
        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; }

        public List<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}
