namespace InvestmentApp.Models
{
    public class Watchlist
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int InvsetmentId { get; set; }

        public Investment Investment { get; set; }
    }
}
