namespace back_end.Models
{
    public class ExchangeCryptoRate
    {
        public string BaseCurrancyName { get; set; }
        public string Date { get; set; }
        public string Symbol { get; set; }
        public decimal Rate { get; set; }
        public string? Difference { get; set; }
        public string? PreviousDate { get; set; }
    }
}
