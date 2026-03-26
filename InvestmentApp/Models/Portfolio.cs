namespace InvestmentApp.Models
{
    public class Portfolio
    {
        public int Id { get; set; }

        public string UserId { get; set; }
        public int InvestmentId { get; set; }
        public decimal Amount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public Investment Investment { get; set; }
    }
}
