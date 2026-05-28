namespace Cinema.Models.ViewModels
{
    public class StatsViewModel
    {
        // Фільтри
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        // Загальні показники
        public int TotalTicketsSold { get; set; }
        public decimal TotalRevenue { get; set; }

        // Дані для графіка "Топ фільмів" (Pie Chart)
        public List<string> MovieTitles { get; set; } = new List<string>();
        public List<int> MovieTicketCounts { get; set; } = new List<int>();

        // Дані для графіка "Продажі по днях" (Line Chart)
        public List<string> DateLabels { get; set; } = new List<string>();
        public List<decimal> DailyRevenue { get; set; } = new List<decimal>();
    }
}