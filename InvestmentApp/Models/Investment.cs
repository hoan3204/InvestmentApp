namespace InvestmentApp.Models
{
    public class Investment
    {
        public int Id { get; set; }

        public string Name { get; set; } //ten du an 
        public string Type { get; set; } //co phieu, crypto
        public decimal ExpectedReturn { get; set;} // %loi nhuan
        public int Duration { get; set; } //so ngay
        public string RiskLevel { get; set; } //low, medium, hight
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

    }
}
