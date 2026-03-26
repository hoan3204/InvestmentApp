namespace InvestmentApp.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; } //deposit, invset
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

}
